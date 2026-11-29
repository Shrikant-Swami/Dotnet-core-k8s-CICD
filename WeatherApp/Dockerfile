# Stage 1: build the app
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY WeatherApp.csproj .
RUN dotnet restore WeatherApp.csproj

COPY . .
RUN dotnet publish WeatherApp.csproj -c Release -o /app/publish --no-restore

# Stage 2: run the app
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "WeatherApp.dll"]