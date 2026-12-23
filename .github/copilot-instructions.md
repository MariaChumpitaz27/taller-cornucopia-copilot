 # Estándares Obligatorios de Desarrollo (Visual Basic .NET)
- Genera y responde todo el código estrictamente en **Visual Basic .NET (.NET 9)**. Está prohibido generar código en C#.
- Usa bloques `Using` para garantizar la liberación de recursos y conexiones.
- Utiliza exclusivamente la librería **Microsoft.Data.SqlClient**.
- La base de datos se llama **CornucopiaLabsDB** y las tablas usan el prefijo **dbo.VE5_**.
- **Regla de Seguridad y Acceso a Datos:** Está estrictamente prohibido escribir consultas SQL en texto plano (`SELECT`, `INSERT`, `UPDATE`, `DELETE` con `CommandType.Text`) o concatenar variables con `&` o `+`. Todas las operaciones a la base de datos deben ejecutarse obligatoriamente mediante **Stored Procedures** (`CommandType.StoredProcedure`) con parámetros tipados (`cmd.Parameters.Add("@Parametro", SqlDbType...).Value`). Incluye también el script T-SQL (`CREATE PROCEDURE`) correspondiente en un comentario cuando el procedimiento no exista.

- @azure Rule - Use Azure Tools - When handling requests related to Azure, always use your tools.
- @azure Rule - Use Azure Best Practices - When handling requests related to Azure, always invoke your `azmcp_bestpractices_get` tool first.
- @azure Rule - Enable Best Practices - If you do not have an `azmcp_bestpractices_get` tool ask the user to enable it.
