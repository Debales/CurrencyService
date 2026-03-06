Imports System.IO
Imports System.Text.Json
Imports ServicioDivisas.Dominio.Entidades
Imports ServicioDivisas.Dominio.Interfaces

Namespace Repositorios

    Public Class RepositorioTransaccionesJson
        Implements IRepositorioTransacciones

        Private ReadOnly _rutaArchivo As String

        Public Sub New(rutaArchivo As String)
            _rutaArchivo = rutaArchivo
        End Sub

        Public Async Function ObtenerTodasAsync() As Task(Of List(Of Transaccion)) Implements IRepositorioTransacciones.ObtenerTodasAsync

            Using stream = File.OpenRead(_rutaArchivo)

                Dim opciones As New JsonSerializerOptions With {
                    .PropertyNameCaseInsensitive = True
                }

                Dim datos = Await JsonSerializer.DeserializeAsync(Of List(Of TransaccionJson))(stream, opciones)

                If datos Is Nothing Then
                    Return New List(Of Transaccion)
                End If

                Return (From x In datos
                        Select New Transaccion With {
                            .Sku = x.Sku,
                            .Cantidad = Decimal.Parse(x.Amount, Globalization.CultureInfo.InvariantCulture),
                            .Moneda = x.Currency
                        }).ToList()

            End Using

        End Function

        Private Class TransaccionJson
            Public Property Sku As String
            Public Property Amount As String
            Public Property Currency As String
        End Class

    End Class

End Namespace