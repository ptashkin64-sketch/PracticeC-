# PracticeC-

## Инструкция по запуску приложения
Для запуска приложения нужно использовать docker  
В файлах проекта есть файл docker-compose.yml  
В котором находятся настройки для Postgres

### Команда для запуска Postgres в Docker
```bash
docker compose up
```
### Установить зависимости
1. через NuGet  
2. Вручную  
```bash
dotnet tool install --global dotnet-ef

dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL

dotnet add package Microsoft.EntityFrameworkCore.Design
```
3. Собрать проект  
4. Запустить проект http  

### Использование приложения
При запуске приложения открывается окно браузера с страничкой swagger 
в котором описаны endpointы приложения  
Помимо endpoint по заданию есть 2 служебных  
```bash
POST  http://localhost:5026/api/collect/{productName}
```
Пример:  
```bash
POST  http://localhost:5026/api/collect/Jenkins
```
Данный endpoint запрашивает информацию со сторонних ресурсов (GitHub)  
После этого можно использовать endpoint по заданию
