Imports System.IO
Imports System.Text.Json
Imports ServicioDivisas.Dominio.Entidades
Imports ServicioDivisas.Dominio.Interfaces

Namespace Repositorios

    Public Class RepositorioTiposCambioJson
        Implements IRepositorioTiposCambio

        Private ReadOnly _rutaArchivo As String

        Public Sub New(rutaArchivo As String)
            _rutaArchivo = rutaArchivo
        End Sub

        Public Async Function ObtenerTodosAsync() As Task(Of List(Of TipoCambio)) Implements IRepositorioTiposCambio.ObtenerTodosAsync

            Using stream = File.OpenRead(_rutaArchivo)

                Dim opciones As New JsonSerializerOptions With {
                    .PropertyNameCaseInsensitive = True
                }

                Dim datos = Await JsonSerializer.DeserializeAsync(Of List(Of TipoCambioJson))(stream, opciones)

                If datos Is Nothing Then
                    Return New List(Of TipoCambio)
                End If

                Return (From x In datos
                        Select New TipoCambio With {
                            .MonedaOrigen = x.From,
                            .MonedaDestino = x.To,
                            .Tasa = Decimal.Parse(x.Rate, Globalization.CultureInfo.InvariantCulture)
                        }).ToList()

            End Using

        End Function

        Private Class TipoCambioJson
            Public Property [From] As String
            Public Property [To] As String
            Public Property Rate As String
        End Class

    End Class

End Namespace