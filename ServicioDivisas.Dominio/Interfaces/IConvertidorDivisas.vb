Imports ServicioDivisas.Dominio.Entidades

Namespace Interfaces

    Public Interface IConvertidorDivisas

        Function ConvertirAsync(cantidad As Decimal,
                                monedaOrigen As String,
                                monedaDestino As String,
                                tiposCambio As List(Of TipoCambio)) As Task(Of Decimal)

    End Interface

End Namespace