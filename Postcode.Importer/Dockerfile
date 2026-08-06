# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Postcode.Importer/Postcode.Importer.csproj", "Postcode.Importer/"]
RUN dotnet restore "Postcode.Importer/Postcode.Importer.csproj"

COPY . .

WORKDIR "/src/Postcode.Importer"
RUN dotnet publish "Postcode.Importer.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Postcode.Importer.dll"]