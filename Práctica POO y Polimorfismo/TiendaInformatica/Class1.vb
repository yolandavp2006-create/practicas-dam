Public MustInherit Class Dispositivo
    Private _marca As String
    Private _precioBase As Double
    Public Shared Impuesto As Double = 0.21

    Public Sub New(marca As String, precioBase As Double)
        Me._marca = marca
        Me._precioBase = precioBase
    End Sub

    Public Overridable Function CalcularPrecioFinal() As Double
        Return Me._precioBase + Impuesto
    End Function

    Public Property marca As String
        Get
            Return _marca
        End Get
        Set(value As String)
            _marca = value
        End Set
    End Property

    Public Property precioBase As Double
        Get
            Return _precioBase
        End Get
        Set(value As Double)
            _precioBase = value
        End Set
    End Property
End Class
