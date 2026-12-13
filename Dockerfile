
# ==========================================
# ETAPA 1: Construcción de la aplicación
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copiar el archivo del proyecto
COPY ["HolaMundoDocker.csproj", "./"]

# Restaurar dependencias
RUN dotnet restore "HolaMundoDocker.csproj"

# Copiar el resto del código
COPY . .

# Compilar y publicar
RUN dotnet publish "HolaMundoDocker.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# ==========================================
# ETAPA 2: Imagen final
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Copiar la aplicación publicada
COPY --from=build /app/publish .

# Configurar el puerto
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

# Ejecutar la aplicación
ENTRYPOINT ["dotnet", "HolaMundoDocker.dll"]
