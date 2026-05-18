# Reservation Manager API

ポートフォリオ用の予約管理 REST API です。病院の診察枠、ジムのトレーナー予約、美容室の施術枠、会議室予約など、**リソース（予約対象）× 時間帯** のモデルにそのまま応用できる設計です。

## プロジェクト概要

- ユーザー登録・JWT ログイン
- リソース（会議室など）の管理（Admin）
- 予約の作成・一覧・詳細・キャンセル
- 重複予約の禁止、営業時間・過去日時のバリデーション
- 予約ステータス（Pending / Confirmed / Canceled）の管理

## 使用技術

| カテゴリ | 技術 |
|---------|------|
| ランタイム | .NET 8 |
| API | ASP.NET Core Web API |
| ORM | EF Core 8 |
| DB | PostgreSQL 16 |
| 認証 | JWT Bearer |
| 認可 | Role ベース（User / Admin） |
| マッピング | AutoMapper |
| バリデーション | FluentValidation |
| テスト | xUnit, EF Core InMemory, Moq |
| コンテナ | Docker, docker-compose |

## 機能一覧

| 機能 | 説明 |
|------|------|
| ユーザー登録 | メール・パスワードで一般ユーザー作成 |
| ログイン | JWT トークン発行 |
| 自分の情報取得 | `/auth/me` |
| リソース一覧 | 有効なリソースのみ取得 |
| リソース CRUD | Admin のみ |
| 予約作成 | 重複・営業時間・過去日時を検証 |
| 自分の予約一覧 | ログインユーザーの予約のみ |
| 予約詳細 | 自分の予約のみ（Admin は全件可） |
| 予約キャンセル | ユーザー自身 / Admin |
| 全予約確認 | Admin のみ |
| 予約承認 | Pending → Confirmed（Admin） |

## API 一覧

| メソッド | パス | 認可 | 説明 |
|---------|------|------|------|
| POST | `/auth/register` | 匿名 | ユーザー登録 |
| POST | `/auth/login` | 匿名 | ログイン（JWT 取得） |
| GET | `/auth/me` | 認証済み | 自分の情報 |
| GET | `/resources` | 認証済み | リソース一覧 |
| POST | `/admin/resources` | Admin | リソース作成 |
| PUT | `/admin/resources/{id}` | Admin | リソース更新 |
| DELETE | `/admin/resources/{id}` | Admin | リソース削除 |
| POST | `/reservations` | 認証済み | 予約作成 |
| GET | `/reservations/me` | 認証済み | 自分の予約一覧 |
| GET | `/reservations/{id}` | 認証済み | 予約詳細 |
| PATCH | `/reservations/{id}/cancel` | 認証済み | 自分の予約キャンセル |
| GET | `/admin/reservations` | Admin | 全予約一覧 |
| PATCH | `/admin/reservations/{id}/confirm` | Admin | 予約承認 |
| PATCH | `/admin/reservations/{id}/cancel` | Admin | 予約キャンセル |

## DB 設計

### Users

| カラム | 型 | 説明 |
|--------|-----|------|
| Id | uuid | PK |
| Email | varchar(256) | 一意、ログイン ID |
| PasswordHash | text | BCrypt ハッシュ |
| Role | varchar | User / Admin |
| CreatedAt | timestamptz | 作成日時（UTC） |
| UpdatedAt | timestamptz | 更新日時（UTC） |

### Resources

| カラム | 型 | 説明 |
|--------|-----|------|
| Id | uuid | PK |
| Name | varchar(200) | リソース名 |
| Description | varchar(1000) | 説明 |
| IsActive | bool | 有効フラグ |
| CreatedAt | timestamptz | 作成日時 |
| UpdatedAt | timestamptz | 更新日時 |

### Reservations

| カラム | 型 | 説明 |
|--------|-----|------|
| Id | uuid | PK |
| UserId | uuid | FK → Users |
| ResourceId | uuid | FK → Resources |
| StartTime | timestamptz | 開始（UTC） |
| EndTime | timestamptz | 終了（UTC） |
| Status | varchar | Pending / Confirmed / Canceled |
| CreatedAt | timestamptz | 作成日時 |
| UpdatedAt | timestamptz | 更新日時 |

## ER 図

```mermaid
erDiagram
    Users ||--o{ Reservations : makes
    Resources ||--o{ Reservations : has

    Users {
        uuid Id PK
        string Email UK
        string PasswordHash
        string Role
        datetime CreatedAt
        datetime UpdatedAt
    }

    Resources {
        uuid Id PK
        string Name
        string Description
        bool IsActive
        datetime CreatedAt
        datetime UpdatedAt
    }

    Reservations {
        uuid Id PK
        uuid UserId FK
        uuid ResourceId FK
        datetime StartTime
        datetime EndTime
        string Status
        datetime CreatedAt
        datetime UpdatedAt
    }
```

## 予約作成の流れ

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant ReservationService
    participant DB

    Client->>API: POST /reservations (JWT)
    API->>ReservationService: CreateAsync()
    ReservationService->>ReservationService: UTC 正規化
    ReservationService->>ReservationService: 時刻ルール検証
    ReservationService->>DB: リソース存在・有効確認
    ReservationService->>DB: 重複予約チェック
    ReservationService->>DB: 予約 INSERT (Pending)
    DB-->>ReservationService: 保存完了
    ReservationService-->>API: ReservationResponse
    API-->>Client: 201 Created
```

1. JWT でユーザーを特定
2. 開始・終了時刻を UTC に正規化
3. `StartTime >= EndTime`、過去日時、営業時間、30分単位を検証
4. リソースの存在・有効性を確認
5. 同一リソースで重複する予約がないか DB を検索
6. 問題なければ `Pending` で保存

## 重複判定ロジック

同じ `ResourceId` について、**Canceled 以外**の既存予約と次の条件が両方成立すれば重複とみなします。

```
既存予約.StartTime < 新規予約.EndTime
かつ
新規予約.StartTime < 既存予約.EndTime
```

これは時間区間の重なり判定（半開区間ではなく閉区間的な重なり）です。

例: 既存 10:00〜11:00、新規 10:30〜11:30 → 重複（409 Conflict）

Canceled の予約は重複判定から除外されるため、キャンセル後は同じ枠に再予約できます。

## 認証方法

1. `POST /auth/login` でメール・パスワードを送信
2. レスポンスの `token` を取得
3. 以降のリクエストに `Authorization: Bearer {token}` ヘッダーを付与

### 初期 Admin アカウント（シード）

| 項目 | 値 |
|------|-----|
| Email | admin@example.com |
| Password | Admin123! |

## Role 認可の説明

| Role | 権限 |
|------|------|
| User | 自分の予約の作成・参照・キャンセル、リソース一覧 |
| Admin | 上記に加え、リソース CRUD、全予約の参照・承認・キャンセル |

Admin API には `[Authorize(Roles = "Admin")]` を付与しています。

## 起動手順（ローカル）

### 前提

- .NET 8 SDK
- PostgreSQL（ローカルまたは Docker）

### 1. PostgreSQL を起動

```bash
docker run -d --name reservation-postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=reservation_db -p 5432:5432 postgres:16-alpine
```

### 2. 接続文字列を確認

`ReservationManagerApi/appsettings.json` の `ConnectionStrings:DefaultConnection` を環境に合わせて編集します。

### 3. API を起動

```bash
cd ReservationManagerApi
dotnet run
```

起動時に EF Core マイグレーションとシードが自動実行されます。

- Swagger UI: http://localhost:5xxx/swagger （ポートは起動ログを確認）

## Docker 起動手順

```bash
docker compose up --build
```

- API: http://localhost:8080/swagger
- PostgreSQL: localhost:5432

## Swagger 確認方法

1. ブラウザで Swagger UI を開く
2. `POST /auth/login` で Admin または一般ユーザーでログイン
3. 右上 **Authorize** に `Bearer {token}` を入力
4. 以下の順で動作確認:
   - `POST /admin/resources` でリソース作成（Admin）
   - `GET /resources` で一覧確認
   - `POST /reservations` で予約作成（UTC・30分単位・09:00〜18:00）
   - 同じ時間帯で再度 `POST /reservations` → **409 Conflict**
   - `PATCH /reservations/{id}/cancel` でキャンセル

### 予約作成の時刻例（UTC）

明日の 10:00〜10:30:

```json
{
  "resourceId": "{リソースのGUID}",
  "startTime": "2026-05-19T10:00:00Z",
  "endTime": "2026-05-19T10:30:00Z"
}
```

## テスト実行方法

```bash
dotnet test
```

テスト内容:

- 予約作成の正常系
- 重複予約の拒否
- Canceled 予約の重複除外
- 過去日時・営業時間外の拒否
- ユーザー登録・重複メール・ログイン失敗

## 工夫した点

- **Controller に業務ロジックを置かず** Service 層に集約
- **Request / Response DTO** を分離し AutoMapper で変換
- **共通例外 Middleware** で API エラーレスポンスを統一
- **重複判定を DB クエリ**で実施（Canceled 除外）
- **JWT + Role** による実務的な認証・認可
- **Docker Compose** で API + DB を一括起動可能

## 今後の改善点

- タイムゾーン設定（営業時間を JST などローカルタイムで扱う）
- リソースごとの営業時間・定休日
- ページネーション・フィルタ（日付範囲、ステータス）
- リフレッシュトークン
- 監査ログ・通知（メール / Slack）
- 統合テスト（WebApplicationFactory）
- CI/CD パイプライン

## フォルダ構成

```
ReservationManagerApi/
├── Controllers/          # API エンドポイント
├── Services/             # 業務ロジック
├── Services/Interfaces/
├── Data/                 # DbContext, マイグレーション
├── Models/               # エンティティ
├── Dtos/Requests/
├── Dtos/Responses/
├── Mappings/             # AutoMapper
├── Middleware/           # 例外処理
├── Common/               # 定数・設定・例外
└── Validators/           # FluentValidation
ReservationManagerApi.Tests/
Dockerfile
docker-compose.yml
```

## ライセンス

ポートフォリオ用途のサンプル実装です。
