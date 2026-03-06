Imports ServicioDivisas.Aplicacion.DTOs
Imports ServicioDivisas.Dominio.Entidades

Namespace Servicios

    Public Interface IServicioTransacciones

        Function ObtenerTodasAsync() As Task(Of List(Of Transaccion))

        Function ObtenerTodosLosTiposCambioAsync() As Task(Of List(Of TipoCambio))

        Function ObtenerPorSkuEnEurAsync(sku As String) As Task(Of ResultadoTransaccionesSkuDto)

    End Interface

End Namespace