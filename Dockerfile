FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/Matchly.Domain/Matchly.Domain.csproj src/Matchly.Domain/
COPY src/Matchly.Application/Matchly.Application.csproj src/Matchly.Application/
COPY src/Matchly.Infrastructure/Matchly.Infrastructure.csproj src/Matchly.Infrastructure/
COPY src/Matchly.Api/Matchly.Api.csproj src/Matchly.Api/

RUN dotnet restore src/Matchly.Api/Matchly.Api.csproj

COPY src/ src/

RUN dotnet publish src/Matchly.Api/Matchly.Api.csproj \
    -c Release \
    --no-restore \
    -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "Matchly.Api.dll"]
