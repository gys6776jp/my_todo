# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY src/Presentation.Client/Presentation.Client.csproj src/Presentation.Client/
COPY src/Presentation.Server/Presentation.Server.csproj src/Presentation.Server/
COPY src/Application/Application.csproj src/Application/
COPY src/Infrastructure/Infrastructure.csproj src/Infrastructure/
COPY src/Domain/Domain.csproj src/Domain/
COPY src/Shared/Shared.csproj src/Shared/

# Restore dependencies
RUN dotnet restore src/Presentation.Server/Presentation.Server.csproj

# Copy all source files
COPY src/ src/

# Build the projects
WORKDIR /src/src/Presentation.Client
RUN dotnet build -c Release -o /app/build/client

WORKDIR /src/src/Presentation.Server
RUN dotnet build -c Release -o /app/build/server

# Publish stage
FROM build AS publish
WORKDIR /src
RUN dotnet publish src/Presentation.Client/Presentation.Client.csproj -c Release -o /app/publish/client /p:UseAppHost=false
RUN dotnet publish src/Presentation.Server/Presentation.Server.csproj -c Release -o /app/publish/server /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish/server .
COPY --from=publish /app/publish/client/wwwroot ./wwwroot
EXPOSE 8080
EXPOSE 443
ENTRYPOINT ["dotnet", "Presentation.Server.dll"]
