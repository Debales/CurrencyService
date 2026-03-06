Imports ServicioDivisas.Dominio.Entidades

Namespace Interfaces

    Public Interface IRepositorioTransacciones

        Function ObtenerTodasAsync() As Task(Of List(Of Transaccion))

    End Interface

End Namespace