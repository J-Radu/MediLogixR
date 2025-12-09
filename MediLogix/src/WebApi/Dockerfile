# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["src/WebApi/WebApi.csproj", "src/WebApi/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
COPY ["src/Shared/Shared.csproj", "src/Shared/"]
COPY ["src/Modules/DeviceManagement/DeviceManagement.csproj", "src/Modules/DeviceManagement/"]
COPY ["src/Modules/EmployeeManagement/EmployeeManagement.csproj", "src/Modules/EmployeeManagement/"]
COPY ["src/Modules/IdentityAccess/IdentityAccess.csproj", "src/Modules/IdentityAccess/"]
COPY ["src/Modules/Compliance/Compliance.csproj", "src/Modules/Compliance/"]
COPY ["src/Modules/Audit/Audit.csproj", "src/Modules/Audit/"]

# Restore dependencies
RUN dotnet restore "src/WebApi/WebApi.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/src/WebApi"
RUN dotnet build "WebApi.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MediLogix.src.WebApi.dll"]
