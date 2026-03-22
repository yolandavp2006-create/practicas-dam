Imports System
Imports TiendaInformatica

Module Program
    Sub Main(args As String())

        Dim listaProductos As New ArrayList()
        Dim pc As New Ordenador("HP", 2000.0)
        Dim ipad As New Tablet("iPad Air 5th Gen", 500.0)

        Dim pedido1 As New Pedido(101, EstadoPedido.Pendiente, ipad)
        Dim pedido2 As New Pedido(102, EstadoPedido.Enviado, pc)

        listaProductos.Add(pc)
        listaProductos.Add(ipad)

        For Each producto As Dispositivo In listaProductos
            Console.WriteLine("Marca: " & producto.marca & " - Precio Final: " & producto.CalcularPrecioFinal() & "€")
        Next

        pedido1.MostrarEstado()
        pedido2.MostrarEstado()

    End Sub
End Module
