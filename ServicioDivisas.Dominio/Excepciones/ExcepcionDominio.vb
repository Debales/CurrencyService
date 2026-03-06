Namespace Excepciones

    Public Class ExcepcionDominio
        Inherits Exception

        Public Sub New()
            MyBase.New()
        End Sub

        Public Sub New(mensaje As String)
            MyBase.New(mensaje)
        End Sub

        Public Sub New(mensaje As String, excepcionInterna As Exception)
            MyBase.New(mensaje, excepcionInterna)
        End Sub

    End Class

End Namespace