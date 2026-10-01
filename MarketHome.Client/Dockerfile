# --- Etapa de Compilación ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["MarketHome.sln", "./"]
COPY ["MarketHome.Core/MarketHome.Core.csproj", "MarketHome.Core/"]
COPY ["MarketHome.Client/MarketHome.Client.csproj", "MarketHome.Client/"]
COPY ["MarketHome.Contracts/MarketHome.Contracts.csproj", "MarketHome.Contracts/"]
COPY ["MarketHome.Shared/MarketHome.Shared.csproj", "MarketHome.Shared/"]

RUN dotnet restore "MarketHome.Client/MarketHome.Client.csproj"

COPY . .
WORKDIR "/src/MarketHome.Client"
RUN dotnet publish "MarketHome.Client.csproj" -c Release -o /app/publish

# --- Etapa de Servidor Web (Nginx) ---
FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html

# Copiar los archivos estáticos publicados de Blazor al directorio web de Nginx
COPY --from=build /app/publish/wwwroot .

# (Opcional) Si tienes una configuración personalizada de Nginx para manejar rutas de Blazor SPA, la puedes copiar aquí.
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]