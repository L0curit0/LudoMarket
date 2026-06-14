# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore
COPY ["Host/Host.csproj", "Host/"]
RUN dotnet restore "Host/Host.csproj"

# Copy everything and build
COPY . .
WORKDIR "/src/Host"
RUN dotnet build "Host.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "Host.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Environment variables for Telegram (override via .env or docker-compose)
ENV Telegram__BotToken=""
ENV Telegram__ChatId=""
ENV Telegram__Enabled="true"

EXPOSE 8080
ENTRYPOINT ["dotnet", "Host.dll"]
