# --- Etapa de Compilación y Publicación ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar el archivo de proyecto y restaurar dependencias (optimiza la caché de Docker)
COPY ["MarketHome.sln", "./"]
COPY ["MarketHome.API/MarketHome.API.csproj", "MarketHome.API/"]
COPY ["MarketHome.Contracts/MarketHome.Contracts.csproj", "MarketHome.Contracts/"]
COPY ["MarketHome.Core/MarketHome.Core.csproj", "MarketHome.Core/"]
COPY ["MarketHome.Infrastructure/MarketHome.Infrastructure.csproj", "MarketHome.Infrastructure/"]
COPY ["MarketHome.Services/MarketHome.Services.csproj", "MarketHome.Services/"]
COPY ["MarketHome.Shared/MarketHome.Shared.csproj", "MarketHome.Shared/"]

RUN dotnet restore "MarketHome.API/MarketHome.API.csproj"

# Copiar el resto del código fuente y compilar en modo Release
COPY . .
WORKDIR "/src/MarketHome.API"
RUN dotnet publish "MarketHome.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# --- Etapa de Ejecución ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MarketHome.API.dll"]