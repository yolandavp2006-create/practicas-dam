Public Structure Pedido
    Public id As Integer
    Public estado As EstadoPedido
    Public producto As Dispositivo

    Public Sub New(id As Integer, estado As EstadoPedido, producto As Dispositivo)
        Me.id = id
        Me.estado = estado
        Me.producto = producto
    End Sub
    Public Sub MostrarEstado()
        If estado = EstadoPedido.Pendiente Then
            Console.WriteLine("Pedido Pendiente")
        ElseIf estado = EstadoPedido.Procesado Then
            Console.WriteLine("Pedido Procesado")
        ElseIf estado = EstadoPedido.Enviado Then
            Console.WriteLine("Pedido Enviado")
        ElseIf estado = EstadoPedido.Entregado Then
            Console.WriteLine("Pedido Entregado")
        End If
    End Sub
End Structure
