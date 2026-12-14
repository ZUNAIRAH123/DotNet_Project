# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/GadgetGhar.Web/GadgetGhar.Web.csproj src/GadgetGhar.Web/
RUN dotnet restore src/GadgetGhar.Web/GadgetGhar.Web.csproj
COPY src/ src/
RUN dotnet publish src/GadgetGhar.Web/GadgetGhar.Web.csproj -c Release -o /app/publish --no-restore

# Runtime stage (smaller, no SDK, runs as a non-root user)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/data/uploads /app/data/keys && chown -R $APP_UID /app/data
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080 \
    Storage__UploadPath=/app/data/uploads \
    DataProtection__KeysPath=/app/data/keys
EXPOSE 8080
ENTRYPOINT ["dotnet", "GadgetGhar.Web.dll"]
