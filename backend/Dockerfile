FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["PresetShare.Api/PresetShare.Api.csproj", "PresetShare.Api/"]

RUN dotnet restore "PresetShare.Api/PresetShare.Api.csproj"

COPY . .

WORKDIR "/src/PresetShare.Api"
RUN dotnet publish "PresetShare.Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "PresetShare.Api.dll"]
