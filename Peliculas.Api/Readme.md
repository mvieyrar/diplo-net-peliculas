# Instalar los nugets

dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools

# Generar la clase dbcontext

# Configurar el appsettins 
```
"ConnectionStrings": {
    "PeliculaDB": "Server=localhost;Database=test;User Id=sa;Password=Macross#2012; TrustServerCertificate=True;"
  }
```

# verificar si esta isntalado el EF
```
dotnet ef --version
```
Instalar en caso de no tenerlo instalado
```
dotnet tool install --global dotnet-ef
```

# Hacer la migracion
```
dotnet ef migrations add Inicial
```
# Aplicar migración
```
dotnet ef database update
```