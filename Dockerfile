FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Task4/Task4.csproj src/Task4/
RUN dotnet restore src/Task4/Task4.csproj
COPY src/Task4/ src/Task4/
RUN dotnet publish src/Task4/Task4.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Task4.dll"]
