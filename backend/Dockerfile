FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Signalery.Api/Signalery.Api.csproj", "Signalery.Api/"]

RUN dotnet restore "Signalery.Api/Signalery.Api.csproj"

COPY . .

WORKDIR "/src/Signalery.Api"
RUN dotnet publish "Signalery.Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Signalery.Api.dll"]
