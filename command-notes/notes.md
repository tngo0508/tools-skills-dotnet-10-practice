```shell
docker run --cap-add SYS_PTRACE -e 'ACCEPT_EULA=1' -e 'MSSQL_SA_PASSWORD=s3cret-Ninja' -p 1433:1433 --name nw-container -d mcr.microsoft.com/azure-sql-edge:latest
```

# Server
tcp:127.0.0.1,1433

# Username
sa

# Password
s3cret-Ninja

# EF Core

```
dotnet ef dbcontext scaffold "Data Source=127.0.0.1,1433;Initial Catalog=Northwind;User ID=sa;Password=s3cret-Ninja;TrustServerCertificate=true;" Microsoft.EntityFrameworkCore.SqlServer --namespace Northwind.EntityModels --data-annotations
```

# setting enviroment variables

```
export MY_SQL_USR=sa
export MY_SQL_PWD=s3cret-Ninja
```