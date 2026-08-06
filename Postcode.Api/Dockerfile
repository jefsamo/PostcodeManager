# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Postcode.Api/Postcode.Api.csproj", "Postcode.Api/"]
RUN dotnet restore "Postcode.Api/Postcode.Api.csproj"

COPY . .

WORKDIR "/src/Postcode.Api"
RUN dotnet publish "Postcode.Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Postcode.Api.dll"]