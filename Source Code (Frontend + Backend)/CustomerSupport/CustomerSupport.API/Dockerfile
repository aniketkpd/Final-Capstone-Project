# API Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY CustomerSupport.API/*.csproj CustomerSupport.API/
RUN dotnet restore CustomerSupport.API/CustomerSupport.API.csproj
COPY CustomerSupport.API/ CustomerSupport.API/
RUN dotnet publish CustomerSupport.API/CustomerSupport.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "CustomerSupport.API.dll"]
