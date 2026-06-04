# MVC Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY CustomerSupport.MVC/*.csproj CustomerSupport.MVC/
RUN dotnet restore CustomerSupport.MVC/CustomerSupport.MVC.csproj
COPY CustomerSupport.MVC/ CustomerSupport.MVC/
RUN dotnet publish CustomerSupport.MVC/CustomerSupport.MVC.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "CustomerSupport.MVC.dll"]
