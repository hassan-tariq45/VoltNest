FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY VoltNest.Web/VoltNest.Web.csproj VoltNest.Web/
RUN dotnet restore VoltNest.Web/VoltNest.Web.csproj
COPY . .
RUN dotnet publish VoltNest.Web/VoltNest.Web.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "VoltNest.Web.dll"]
