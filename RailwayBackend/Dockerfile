FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Zkopíruje všechny zdrojové kódy z aktuální složky přímo do /app
COPY . .

# Stáhne závislosti a zkompiluje aplikaci
RUN dotnet restore
RUN dotnet publish -c Release -o /out

# Běhové prostředí (odlehčená verze jen pro spuštění serveru)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out ./

# Port, na kterém aplikace poslouchá (Railway dodává PORT proměnnou)
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "SMGBackend.dll"]
