Imports ServicioDivisas.Dominio.Entidades
Imports ServicioDivisas.Dominio.Interfaces
Imports ServicioDivisas.Dominio.Excepciones

Namespace Servicios

    Public Class ConvertidorDivisas
        Implements IConvertidorDivisas

        Public Function ConvertirAsync(cantidad As Decimal,
                                       monedaOrigen As String,
                                       monedaDestino As String,
                                       tiposCambio As List(Of TipoCambio)) As Task(Of Decimal) Implements IConvertidorDivisas.ConvertirAsync

            If String.Equals(monedaOrigen, monedaDestino, StringComparison.OrdinalIgnoreCase) Then
                Return Task.FromResult(cantidad)
            End If

            Dim tipoCambioDirecto =
                (From tc In tiposCambio
                 Where String.Equals(tc.MonedaOrigen, monedaOrigen, StringComparison.OrdinalIgnoreCase) AndAlso
                       String.Equals(tc.MonedaDestino, monedaDestino, StringComparison.OrdinalIgnoreCase)
                 Select tc).FirstOrDefault()

            If tipoCambioDirecto IsNot Nothing Then
                Return Task.FromResult(Math.Round(cantidad * tipoCambioDirecto.Tasa, 2, MidpointRounding.ToEven))
            End If

            Dim conversionIndirecta =
                (From cambioOrigen In tiposCambio
                 From cambioDestino In tiposCambio
                 Where String.Equals(cambioOrigen.MonedaOrigen, monedaOrigen, StringComparison.OrdinalIgnoreCase) AndAlso
                       String.Equals(cambioDestino.MonedaDestino, monedaDestino, StringComparison.OrdinalIgnoreCase) AndAlso
                       String.Equals(cambioOrigen.MonedaDestino, cambioDestino.MonedaOrigen, StringComparison.OrdinalIgnoreCase)
                 Select New With {
                     .TasaOrigen = cambioOrigen.Tasa,
                     .TasaDestino = cambioDestino.Tasa
                 }).FirstOrDefault()

            If conversionIndirecta IsNot Nothing Then
                Dim cantidadIntermedia = Math.Round(cantidad * conversionIndirecta.TasaOrigen, 2, MidpointRounding.ToEven)
                Return Task.FromResult(Math.Round(cantidadIntermedia * conversionIndirecta.TasaDestino, 2, MidpointRounding.ToEven))
            End If

            Throw New ExcepcionDominio($"No existe conversión disponible desde '{monedaOrigen}' hasta '{monedaDestino}'.")

        End Function

    End Class

End Namespace