FROM mcr.microsoft.com/dotnet/sdk:9.0-preview AS build
WORKDIR /src

COPY ["ToDo List API.csproj", "./"]
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0-preview AS final
WORKDIR /app

COPY --from=build /app .

EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT [ "dotnet", "TodoListApi.dll" ]
