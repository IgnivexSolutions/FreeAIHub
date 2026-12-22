# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY FreeAIHub.csproj ./
RUN dotnet restore FreeAIHub.csproj

COPY . ./
RUN dotnet publish FreeAIHub.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Hugging Face Spaces uses port 7860 and runs containers as a non-root user (UID 1000).
ENV ASPNETCORE_URLS=http://0.0.0.0:7860
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 7860

COPY --from=build /app/publish ./

# Ensure SQLite DB and DataProtection keys directory are writable by non-root container users
RUN mkdir -p /app/Data/dpkeys /app/wwwroot/uploads && chmod -R 777 /app

HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
  CMD curl -f http://localhost:7860/health || exit 1

ENTRYPOINT ["dotnet", "FreeAIHub.dll"]
