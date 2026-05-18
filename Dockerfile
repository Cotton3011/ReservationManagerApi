# ビルドステージ
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ReservationManagerApi.sln ./
COPY ReservationManagerApi/ReservationManagerApi.csproj ReservationManagerApi/
RUN dotnet restore ReservationManagerApi/ReservationManagerApi.csproj

COPY ReservationManagerApi/ ReservationManagerApi/
RUN dotnet publish ReservationManagerApi/ReservationManagerApi.csproj -c Release -o /app/publish --no-restore

# 実行ステージ
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ReservationManagerApi.dll"]
