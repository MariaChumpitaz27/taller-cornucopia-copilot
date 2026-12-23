Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class PracticaRefactor

    Private ReadOnly connectionString As String = "Server=localhost;Database=CornucopiaLabsDB;Trusted_Connection=True;TrustServerCertificate=True;"

    ' Código vulnerable listo para refactorizar

    Public Sub BorrarComentario(id As String)
        ' Plan:
        ' 1. Validar y convertir el identificador recibido.
        ' 2. Abrir la conexión mediante Using.
        ' 3. Ejecutar el procedimiento almacenado con un parámetro tipado.
        ' 4. Liberar automáticamente el comando y la conexión.

        Dim comentarioId As Integer

        If Not Integer.TryParse(id, comentarioId) Then
            Throw New ArgumentException("El identificador del comentario no es válido.", NameOf(id))
        End If

        Using conn As New SqlConnection(connectionString)
            conn.Open()

            Using cmd As New SqlCommand("dbo.VE5_BorrarComentario", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = comentarioId
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Procedimiento almacenado requerido:
    '
    ' CREATE PROCEDURE dbo.VE5_BorrarComentario
    '     @Id INT
    ' AS
    ' BEGIN
    '     SET NOCOUNT ON;
    '
    '     DELETE FROM dbo.VE5_Comentarios
    '     WHERE Id = @Id;
    ' END;

End Class


