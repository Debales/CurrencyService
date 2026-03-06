Imports ServicioDivisas.Dominio.Entidades

Namespace Interfaces

    Public Interface IRepositorioTiposCambio

        Function ObtenerTodosAsync() As Task(Of List(Of TipoCambio))

    End Interface

End Namespace