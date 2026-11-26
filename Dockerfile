# Etapa 1: compilación y publicación
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Copiar primero el .csproj para aprovechar la caché de capas de Docker en restore
COPY ControlGastos.csproj ./
RUN dotnet restore ControlGastos.csproj

# Copiar el resto del código fuente y publicar en Release
COPY . ./
RUN dotnet publish ControlGastos.csproj -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: imagen ligera de runtime
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "ControlGastos.dll"]
