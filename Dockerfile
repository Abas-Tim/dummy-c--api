# Stage 1: Build image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY PCComponentsApi/PCComponentsApi.csproj ./PCComponentsApi/
RUN dotnet restore PCComponentsApi/PCComponentsApi.csproj

# Copy all project files and build
COPY PCComponentsApi/ ./PCComponentsApi/
WORKDIR /src/PCComponentsApi
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PCComponentsApi.dll"]
