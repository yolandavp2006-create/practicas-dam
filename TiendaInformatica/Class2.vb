Public Class Ordenador
    Inherits Dispositivo

    Public Sub New(marca As String, precioBase As Double)
        MyBase.New(marca, precioBase)
    End Sub

    Public Overrides Function CalcularPrecioFinal() As Double
        Return MyBase.CalcularPrecioFinal() + 50
    End Function

End Class
