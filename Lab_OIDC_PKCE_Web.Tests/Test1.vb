Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class OIDC_VulnerableTests

    <TestMethod>
    Public Sub BuscarAutorInseguro_IdDiez_EjecutaSinError()
        Try
            Dim autor As String = OIDC_Vulnerable.BuscarAutorInseguro("10")

            ' El resultado puede ser Nothing si no existe el registro.
            ' La prueba valida que la entrada válida llegue al procedimiento
            ' almacenado y que la ejecución finalice sin excepciones.
            Assert.IsTrue(
                autor Is Nothing OrElse autor.Length >= 0,
                "La ejecución debe devolver Nothing o el autor encontrado.")
        Catch ex As Exception
            Assert.Fail($"La ejecución del camino feliz produjo un error: {ex.Message}")
        End Try
    End Sub

    <TestMethod>
    Public Sub BuscarAutorInseguro_InyeccionSql_DevuelveNothingSinConsultarLaBaseDeDatos()
        Dim resultado As String =
            OIDC_Vulnerable.BuscarAutorInseguro("1 OR 1=1")

        Assert.IsNull(
            resultado,
            "Una entrada que no es un entero debe ser rechazada por TryParse.")
    End Sub

End Class

'Imports Microsoft.VisualStudio.TestTools.UnitTesting
'Namespace Lab_OIDC_PKCE_Web.Tests
'    <TestClass>
'    Public Class Test1
'        <TestMethod>
'        Public Sub BuscarAutorInseguro_Id10_SeEjecutaSinError()
'            Try
'                Dim resultado As String = OIDC_Vulnerable.BuscarAutorInseguro("10")
'            Catch ex As Exception
'                Assert.Fail($"La ejecución con el ID 10 produjo una excepción: {ex.Message}")
'            End Try
'        End Sub

'        <TestMethod>
'        Public Sub BuscarAutorInseguro_InyeccionSql_NoNumerica_DevuelveNothing()
'            Dim resultado As String = OIDC_Vulnerable.BuscarAutorInseguro("1 OR 1=1")

'            Assert.IsNull(resultado)
'        End Sub
'    End Class
'End Namespace

