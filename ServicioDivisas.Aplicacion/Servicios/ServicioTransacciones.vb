Imports Microsoft.Extensions.Logging
Imports ServicioDivisas.Aplicacion.DTOs
Imports ServicioDivisas.Dominio.Entidades
Imports ServicioDivisas.Dominio.Interfaces

Namespace Servicios

    Public Class ServicioTransacciones
        Implements IServicioTransacciones

        Private ReadOnly _repositorioTransacciones As IRepositorioTransacciones
        Private ReadOnly _repositorioTiposCambio As IRepositorioTiposCambio
        Private ReadOnly _convertidorDivisas As IConvertidorDivisas
        Private ReadOnly _logger As ILogger(Of ServicioTransacciones)

        Public Sub New(repositorioTransacciones As IRepositorioTransacciones,
                       repositorioTiposCambio As IRepositorioTiposCambio,
                       convertidorDivisas As IConvertidorDivisas,
                       logger As ILogger(Of ServicioTransacciones))

            _repositorioTransacciones = repositorioTransacciones
            _repositorioTiposCambio = repositorioTiposCambio
            _convertidorDivisas = convertidorDivisas
            _logger = logger

        End Sub

        Public Async Function ObtenerTodasAsync() As Task(Of List(Of Transaccion)) Implements IServicioTransacciones.ObtenerTodasAsync

            Try
                Return Await _repositorioTransacciones.ObtenerTodasAsync()
            Catch ex As Exception
                _logger.LogError(ex, "Error al obtener todas las transacciones.")
                Throw
            End Try

        End Function

        Public Async Function ObtenerTodosLosTiposCambioAsync() As Task(Of List(Of TipoCambio)) Implements IServicioTransacciones.ObtenerTodosLosTiposCambioAsync

            Try
                Return Await _repositorioTiposCambio.ObtenerTodosAsync()
            Catch ex As Exception
                _logger.LogError(ex, "Error al obtener todos los tipos de cambio.")
                Throw
            End Try

        End Function

        Public Async Function ObtenerPorSkuEnEurAsync(sku As String) As Task(Of ResultadoTransaccionesSkuDto) Implements IServicioTransacciones.ObtenerPorSkuEnEurAsync

            Try

                Dim transacciones = Await _repositorioTransacciones.ObtenerTodasAsync()
                Dim tiposCambio = Await _repositorioTiposCambio.ObtenerTodosAsync()

                Dim transaccionesSku =
                    (From t In transacciones
                     Where String.Equals(t.Sku, sku, StringComparison.OrdinalIgnoreCase)
                     Select t).ToList()

                Dim resultado As New ResultadoTransaccionesSkuDto With {
                    .sku = sku,
                    .transacciones = New List(Of TransaccionConvertidaDto)
                }

                Dim total As Decimal = 0D

                For Each t In transaccionesSku

                    Dim cantidadEur = Await _convertidorDivisas.ConvertirAsync(
                        t.Cantidad,
                        t.Moneda,
                        "EUR",
                        tiposCambio)

                    Dim dto As New TransaccionConvertidaDto With {
                        .sku = t.Sku,
                        .CantidadOriginal = t.Cantidad,
                        .MonedaOriginal = t.Moneda,
                        .cantidadEur = cantidadEur
                    }

                    resultado.Transacciones.Add(dto)

                    total += cantidadEur

                Next

                resultado.TotalEur = Math.Round(total, 2, MidpointRounding.ToEven)

                Return resultado

            Catch ex As Exception
                _logger.LogError(ex, $"Error al obtener transacciones para SKU {sku}.")
                Throw
            End Try

        End Function

    End Class

End Namespace