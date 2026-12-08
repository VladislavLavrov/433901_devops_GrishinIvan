FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY PropertyManager.Simple.csproj ./
RUN dotnet restore "PropertyManager.Simple.csproj"
COPY . .
RUN dotnet publish "PropertyManager.Simple.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PropertyManager.Simple.dll"]
