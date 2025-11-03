# ==========================================
# Etapa base: entorno de runtime
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# ==========================================
# Etapa build: compila el proyecto
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar los proyectos .csproj
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]

# Restaurar dependencias
RUN dotnet restore "Infrastructure/Infrastructure.csproj"

# Copiar todo el código fuente
COPY . .
WORKDIR "/src/Infrastructure"

# Compilar el proyecto
RUN dotnet build "Infrastructure.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ==========================================
# Publicar
# ==========================================
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Infrastructure.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ==========================================
# Etapa final: runtime
# ==========================================
FROM base AS final
WORKDIR /app

# Copiar la publicación desde la etapa build
COPY --from=publish /app/publish .

# Iniciar la aplicación
CMD ["dotnet", "Infrastructure.dll"]