Imports System.Net
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Http

Public Module BuscarAutorWeb
    Public Sub Registrar(app As WebApplication)
        app.MapPost("/buscar-autor", Async Function(context As HttpContext)
                                          Dim form = Await context.Request.ReadFormAsync()
                                          Dim idTexto As String = form("idComentario").ToString()
                                          Dim idComentario As Integer
                                          Dim resultado As String

                                          If Not Integer.TryParse(idTexto, idComentario) OrElse idComentario < 1 Then
                                              resultado = Mensaje("warning", "Revisa el dato.", "Introduce un ID entero mayor o igual que 1.")
                                          Else
                                              Try
                                                  Dim autor As String = OIDC_Vulnerable.BuscarAutorInseguro(idTexto)

                                                  If autor Is Nothing Then
                                                      resultado = Mensaje("info", "No hemos encontrado resultados.", "Comprueba el ID e inténtalo de nuevo.")
                                                  ElseIf autor = "No se pudo consultar el autor." Then
                                                      resultado = Mensaje("warning", "La consulta no está disponible ahora.", "Inténtalo de nuevo más tarde.")
                                                  Else
                                                      resultado = Mensaje("success", "Autor encontrado:", WebUtility.HtmlEncode(autor))
                                                  End If
                                              Catch ex As Exception
                                                  resultado = Mensaje("warning", "No se ha podido completar la consulta.", "Inténtalo de nuevo más tarde.")
                                              End Try
                                          End If

                                          context.Response.ContentType = "text/html; charset=utf-8"
                                          Await context.Response.WriteAsync(GenerarPagina(resultado))
                                      End Function)
    End Sub

    Public Function GenerarInterfaz(contenido As String) As String
        Return $"<section class='card border-0 shadow-sm mb-4' aria-labelledby='titulo-busqueda'>
            <div class='card-body p-4'>
                <h2 id='titulo-busqueda' class='h4'>Buscar autor por ID</h2>
                <p id='ayuda-id' class='text-secondary'>Introduce un número entero mayor o igual que 1.</p>
                <form id='form-buscar-autor' method='post' action='/buscar-autor' class='row g-3' novalidate>
                    <div class='col-12 col-md-8'>
                        <label for='idComentario' class='form-label fw-semibold'>ID del comentario</label>
                        <input id='idComentario' name='idComentario' type='number' class='form-control' min='1' step='1' required aria-describedby='ayuda-id estado-busqueda' />
                    </div>
                    <div class='col-12 col-md-4 d-flex align-items-end'>
                        <button id='boton-buscar-autor' type='submit' class='btn btn-primary w-100'>
                            <span id='texto-boton'>Buscar autor</span>
                            <span id='indicador-carga' class='spinner-border spinner-border-sm d-none' aria-hidden='true'></span>
                        </button>
                    </div>
                    <div id='estado-busqueda' class='col-12' role='status' aria-live='polite'>{contenido}</div>
                </form>
            </div>
        </section>
        <script>
            document.getElementById('form-buscar-autor').addEventListener('submit', function (evento) {{
                const formulario = evento.currentTarget;
                if (!formulario.checkValidity()) {{
                    evento.preventDefault();
                    formulario.classList.add('was-validated');
                    return;
                }}
                const boton = document.getElementById('boton-buscar-autor');
                boton.disabled = true;
                boton.setAttribute('aria-disabled', 'true');
                document.getElementById('texto-boton').textContent = 'Consultando...';
                document.getElementById('indicador-carga').classList.remove('d-none');
            }});
        </script>"
    End Function

    Private Function GenerarPagina(resultado As String) As String
        Return $"<!DOCTYPE html>
        <html lang='es'>
        <head>
            <meta charset='utf-8' />
            <meta name='viewport' content='width=device-width, initial-scale=1' />
            <title>Resultado de búsqueda</title>
            <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css' rel='stylesheet' integrity='sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH' crossorigin='anonymous' />
        </head>
        <body class='bg-light'>
            <main class='container py-4'>
                <h1 class='h2 mb-4'>Consulta de autores</h1>
                {GenerarInterfaz(resultado)}
                <a class='btn btn-outline-secondary' href='/'>Volver al inicio</a>
            </main>
        </body>
        </html>"
    End Function

    Private Function Mensaje(tipo As String, titulo As String, detalle As String) As String
        Return $"<div class='alert alert-{tipo} mb-0' role='status'><strong>{titulo}</strong> {detalle}</div>"
    End Function
End Module
