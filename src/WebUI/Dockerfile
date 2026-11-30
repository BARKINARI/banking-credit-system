FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/WebUI/WebUI.csproj src/WebUI/

RUN dotnet restore src/WebUI/WebUI.csproj

COPY src/WebUI/ src/WebUI/
RUN dotnet publish src/WebUI/WebUI.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app

RUN apk add --no-cache icu-libs \
    && mkdir -p /app/dataprotection-keys \
    && chown -R $APP_UID:$APP_UID /app

ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .

USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "WebUI.dll"]
