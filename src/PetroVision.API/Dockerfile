# PetroVision API. Build from the repository root:
#   docker build -f src/PetroVision.API/Dockerfile -t petrovision-api .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first (cached while only source files change)
COPY PetroVision.slnx ./
COPY src/PetroVision.DAL/PetroVision.DAL.csproj src/PetroVision.DAL/
COPY src/PetroVision.BLL/PetroVision.BLL.csproj src/PetroVision.BLL/
COPY src/PetroVision.API/PetroVision.API.csproj src/PetroVision.API/
RUN dotnet restore src/PetroVision.API/PetroVision.API.csproj

COPY src/ src/
RUN dotnet publish src/PetroVision.API/PetroVision.API.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# Evidence snapshots live on a volume; create it owned by the non-root "app" user of the base image
RUN mkdir -p /data/evidence && chown -R $APP_UID /data
ENV ASPNETCORE_URLS=http://+:8080 \
    Evidence__Path=/data/evidence
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "PetroVision.API.dll"]
