Imports System.Collections.Concurrent
Imports Microsoft.Data.SqlClient

Public Module OIDC_Vulnerable
    Private ReadOnly connectionString As String = "Server=(localdb)\MSSQLLocalDB;Database=CornucopiaLabsDB;Integrated Security=True;TrustServerCertificate=True;"
    Public CodigosEmitidos As New ConcurrentDictionary(Of String, String)()

    ' Verifica que el usuario exista en tu base de datos local CornucopiaLabsDB
    Public Function ExisteUsuarioEnBD(autor As String) As Boolean
        Dim query As String = "SELECT COUNT(1) FROM dbo.VE5_Comentarios WHERE Autor = @Autor"
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Autor", autor)
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    ' 1. VULNERABLE: Emite un código de autorización sin PKCE
    Public Function EmitirCodigoVulnerable(usuario As String) As String
        If Not ExisteUsuarioEnBD(usuario) Then Return Nothing

        Dim code As String = "AUTH_CODE_" & Guid.NewGuid().ToString("N").Substring(0, 8)
        CodigosEmitidos(code) = usuario
        Return code
    End Function

    ' 2. VULNERABLE: Canjea el code sin exigir code_verifier (permite robo de sesión)
    Public Function CanjearTokenVulnerable(code As String) As String
        Dim usuario As String = ""
        If CodigosEmitidos.TryRemove(code, usuario) Then
            Return $"ID_TOKEN_JWT_VALIDO_PARA_{usuario.ToUpper()}"
        End If
        Return Nothing
    End Function

    'Función que cuenta el número de registros en la tabla VE5_Comentarios usando Microsoft.Data.SqlClient
    Public Function ContarRegistros() As Integer
        Dim query As String = "SELECT COUNT(1) FROM dbo.VE5_Comentarios"
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    ' Plan:
    ' 1. Validar que idComentario sea un entero.
    ' 2. Ejecutar el procedimiento almacenado con un parámetro tipado.
    ' 3. Liberar la conexión y el comando mediante Using.
    ' 4. Devolver Nothing si no existe el comentario o el autor es NULL.
    '
    ' Procedimiento requerido:
    ' CREATE OR ALTER PROCEDURE dbo.VE5_BuscarAutorPorId
    '     @Id INT
    ' AS
    ' BEGIN
    '     SET NOCOUNT ON;
    '     SELECT Autor
    '     FROM dbo.VE5_Comentarios
    '     WHERE Id = @Id;
    ' END;

    Public Function BuscarAutorInseguro(idComentario As String) As String
        Dim id As Integer

        If Not Integer.TryParse(idComentario, id) Then
            Return Nothing
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Using cmd As New SqlCommand("dbo.VE5_BuscarAutorPorId", conn)
                    cmd.CommandType = System.Data.CommandType.StoredProcedure
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id

                    Dim resultado As Object = cmd.ExecuteScalar()

                    If resultado Is Nothing OrElse Convert.IsDBNull(resultado) Then
                        Return Nothing
                    End If

                    Return Convert.ToString(resultado)
                End Using
            End Using
        Catch ex As SqlException
            Return "No se pudo consultar el autor."
        End Try
    End Function

    Public Class ComentarioDto
        Public Property Id As Integer
        Public Property Autor As String
        Public Property Contenido As String
        Public Property FechaCreacion As DateTime
    End Class

    Public Function GenerarReporteOptimizado(comentarios As List(Of String)) As String
        Dim reporte As New System.Text.StringBuilder()

        For Each item As String In comentarios
            reporte.Append("Comentario: ") _
                   .Append(item) _
                   .AppendLine()
        Next

        Return reporte.ToString()
    End Function

    Public Function GenerarReporteSinOptimizar(comentarios As List(Of String)) As String
        Dim reporte As String = ""
        For Each item In comentarios
            reporte = reporte & "Comentario: " & item & vbCrLf
        Next
        Return reporte
    End Function




End Module

