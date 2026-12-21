# build the app
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY CircleClash.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish

# run the app
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CircleClash.dll"]
