#nullable enable
using System;
using System.Collections.Generic;
using System.Text;

namespace GrupoE.RegistrarOrdenDePreparacion;

internal class RegistrarOrdenDePreparacionModelo
{
    public string NombreCliente { get; private set; } = "";
    // Clientes que se pueden elegir: con contrato vigente y stock disponible en Mercaderias.json.
    public List<string> Clientes { get; }
    public List<Deposito> Depositos { get; } = new();
    public Deposito? DepositoSeleccionado { get; private set; }
    public ModalidadEmpaquetado? Modalidad { get; private set; }
    public List<ItemOrden> ItemsOrden { get; } = new();

    public DateTime FechaRetiro { get; set; } = DateTime.Today;
    public string NombreDestinatario { get; set; } = "";
    public string DireccionDestino { get; set; } = "";
    public string NombreTransportista { get; set; } = "";
    public int? DniTransportista { get; set; }
    public string EmpresaTransportista { get; set; } = "";

    public RegistrarOrdenDePreparacionModelo()
    {
        // Mientras no haya login, el cliente se elige de una lista. Al abrir la pantalla queda elegido
        // uno al azar de los clientes con contrato vigente y stock disponible.
        Clientes = Almacenes.ClientesAlmacen.Clientes.Where(c => c.ContratoVigente
            && Almacenes.MercaderiasAlmacen.Mercaderias.Any(m => m.CodigoCliente == c.Codigo && m.CantidadDisponible > 0))
            .Select(c => c.RazonSocial)
            .ToList();
        if (Clientes.Count > 0)
        {
            SeleccionarCliente(Clientes[Random.Shared.Next(Clientes.Count)]);
        }
    }

    // Cambia el cliente de la orden: carga sus depósitos y productos, y la orden empieza de cero.
    // Devuelve el mensaje a mostrar, o null si no había nada cargado.
    public string? SeleccionarCliente(string? nombreCliente)
    {
        if (nombreCliente == null || nombreCliente == NombreCliente)
        {
            return null;
        }

        var clienteEntidad = Almacenes.ClientesAlmacen.Clientes.FirstOrDefault(c => c.RazonSocial == nombreCliente);
        if (clienteEntidad == null)
        {
            return null;
        }

        bool habiaOrden = ItemsOrden.Count > 0;
        NombreCliente = clienteEntidad.RazonSocial;
        codigoCliente = clienteEntidad.Codigo;
        DepositoSeleccionado = null;
        ItemsOrden.Clear();
        Depositos.Clear();

        // Los pallets no tienen una cantidad fija de unidades (cada uno tiene las que se contaron al recibirlo):
        // UnidadesPorPalet queda en 0 y las unidades disponibles se cargan en UnidadesSueltas.
        var productos = Almacenes.ProductosAlmacen.Productos
            .Where(p => p.CodigoCliente == clienteEntidad.Codigo)
            .Select(p => new Producto { Sku = p.Sku, Nombre = p.Descripcion, StockMinimoContratado = p.StockMinimoContratado, UnidadesPorPalet = 0 })
            .ToList();

        // Solo los depósitos donde el cliente tiene mercadería, con su stock disponible (físico - comprometido).
        foreach (var depositoEntidad in Almacenes.DepositosAlmacen.Depositos)
        {
            var stock = Almacenes.MercaderiasAlmacen.Mercaderias
                .Where(m => m.CodigoCliente == clienteEntidad.Codigo && m.CodigoDeposito == depositoEntidad.Codigo)
                .Select(m => new StockProducto
                {
                    Producto = productos.First(p => p.Sku == m.Sku),
                    UnidadesSueltas = m.CantidadDisponible
                })
                .ToList();

            if (stock.Count > 0)
            {
                Depositos.Add(new Deposito { Nombre = depositoEntidad.Nombre, Stock = stock });
            }
        }

        return habiaOrden ? "Se cambió el cliente, la orden actual ha sido reiniciada" : null;
    }

    private string codigoCliente = "";

    // Contenido de cada pallet completo (con CodigoPallet) que el cliente puede pedir a palet cerrado en el depósito.
    // Se descartan los que ya tienen unidades en una orden de selección pendiente y uno por cada orden de
    // preparación a palet cerrado todavía pendiente que pidió ese mismo contenido.
    private static List<string> PalletsLibres(string cliente, string deposito)
    {
        var reservadas = Almacenes.OrdenesSeleccionAlmacen.OrdenesSeleccion
            .Where(s => s.Estado == Almacenes.EstadoOrdenSeleccionEnum.Pendiente && s.CodigoDeposito == deposito)
            .SelectMany(s => s.Renglones)
            .Where(r => r.CodigoCliente == cliente)
            .Select(r => $"{r.Sku}|{r.Posicion.Pasillo}-{r.Posicion.Fila}-{r.Posicion.Nivel}")
            .ToHashSet();

        var libres = Almacenes.MercaderiasAlmacen.Mercaderias
            .Where(m => m.CodigoCliente == cliente && m.CodigoDeposito == deposito)
            .SelectMany(m => m.Ubicaciones.Select(u => (m.Sku, Ubicacion: u)))
            .Where(x => x.Ubicacion.CodigoPallet != null)
            .GroupBy(x => x.Ubicacion.CodigoPallet)
            .Where(p => !p.Any(x => reservadas.Contains(
                $"{x.Sku}|{x.Ubicacion.Posicion.Pasillo}-{x.Ubicacion.Posicion.Fila}-{x.Ubicacion.Posicion.Nivel}")))
            .Select(p => Contenido(p.Select(x => (x.Sku, x.Ubicacion.Cantidad))))
            .ToList();

        foreach (var pedida in Almacenes.OrdenesPreparacionAlmacen.OrdenesPreparacion
                     .Where(p => p.Estado == Almacenes.EstadoOrdenPreparacionEnum.Pendiente
                                 && p.Modalidad == Almacenes.ModalidadEmpaquetadoEnum.PaletCerrado
                                 && p.CodigoCliente == cliente && p.CodigoDeposito == deposito))
        {
            libres.Remove(Contenido(pedida.Renglones.Select(r => (r.Sku, r.Cantidad))));
        }
        return libres;
    }

    // Contenido de un pallet o de una orden, con sus SKU ordenados: "ELS-2001 x 20 + ELS-2002 x 10".
    private static string Contenido(IEnumerable<(string Sku, int Cantidad)> lineas)
    {
        return string.Join(" + ", lineas
            .GroupBy(l => l.Sku)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => $"{g.Key} x {g.Sum(l => l.Cantidad)}"));
    }

    private Almacenes.MercaderiaEntidad MercaderiaDe(Producto producto)
    {
        var depositoEntidad = Almacenes.DepositosAlmacen.Depositos.First(d => d.Nombre == DepositoSeleccionado!.Nombre);
        return Almacenes.MercaderiasAlmacen.Mercaderias.First(m => m.CodigoCliente == codigoCliente
            && m.CodigoDeposito == depositoEntidad.Codigo && m.Sku == producto.Sku);
    }

    public bool RequiereDatosEtiquetado => Modalidad == ModalidadEmpaquetado.Fullfilment;

    public DateTime FechaMinimaRetiro => DateTime.Today;

    // Las dos modalidades se piden en unidades por SKU; a palet cerrado, la orden es el contenido de un pallet.
    public string UnidadDeCantidad => "unidades";

    public List<Producto> ProductosDisponibles =>
        DepositoSeleccionado?.Stock.Select(s => s.Producto).ToList() ?? new List<Producto>();

    public string? SeleccionarDeposito(Deposito? deposito)
    {
        if (deposito == DepositoSeleccionado)
        {
            return null;
        }

        bool habiaDepositoSeleccionado = DepositoSeleccionado != null;
        DepositoSeleccionado = deposito;
        ItemsOrden.Clear();

        if (!habiaDepositoSeleccionado)
        {
            return null;
        }

        return "Se cambió el depósito, la orden actual ha sido reiniciada";
    }

    public string? SeleccionarModalidad(ModalidadEmpaquetado? modalidad)
    {
        if (modalidad == Modalidad)
        {
            return null;
        }

        Modalidad = modalidad;

        if (ItemsOrden.Count == 0)
        {
            return null;
        }

        ItemsOrden.Clear();
        return "Se cambió la modalidad de empaquetado, la orden actual ha sido reiniciada";
    }

    public bool EsCaracterValidoParaNombre(char caracter)
    {
        return char.IsLetter(caracter) || caracter == ' ';
    }

    public string QuitarCaracteresInvalidosDeNombre(string nombre)
    {
        return new string(nombre.Where(EsCaracterValidoParaNombre).ToArray());
    }

    public string? AgregarProducto(Producto? producto, int? cantidad)
    {
        if (Modalidad == null)
        {
            return "Error: seleccione una modalidad de empaquetado antes de agregar productos";
        }

        if (DepositoSeleccionado == null || producto == null || cantidad == null || cantidad <= 0)
        {
            return "Error: seleccione un producto e ingrese una cantidad mayor a cero";
        }

        StockProducto? stock = DepositoSeleccionado.Stock.Find(s => s.Producto == producto);
        ItemOrden? item = ItemsOrden.Find(i => i.Producto == producto);
        int cantidadYaEnOrden = item?.Cantidad ?? 0;
        int cantidadDisponible = stock?.CantidadUnidades ?? 0;

        if (cantidadDisponible < cantidadYaEnOrden + cantidad.Value)
        {
            return "Error: Stock insuficiente";
        }

        if (item == null)
        {
            ItemsOrden.Add(new ItemOrden { Producto = producto, Cantidad = cantidad.Value });
        }
        else
        {
            item.Cantidad += cantidad.Value;
        }

        return null;
    }

    // Quita de la orden el producto seleccionado en la lista. Devuelve el error a mostrar, o null si se quitó.
    public string? EliminarProducto(int indice)
    {
        if (indice < 0 || indice >= ItemsOrden.Count)
        {
            return "Seleccione el producto que desea eliminar de la orden";
        }

        ItemsOrden.RemoveAt(indice);
        return null;
    }

    // Devuelve el error a mostrar, o null si la orden se puede confirmar.
    public string? ValidarOrden()
    {
        bool faltanDatosEtiquetado = RequiereDatosEtiquetado
            && (string.IsNullOrWhiteSpace(NombreDestinatario) || string.IsNullOrWhiteSpace(DireccionDestino));

        if (DepositoSeleccionado == null || Modalidad == null || faltanDatosEtiquetado
            || string.IsNullOrWhiteSpace(NombreTransportista)
            || DniTransportista == null
            || string.IsNullOrWhiteSpace(EmpresaTransportista))
        {
            return "Error: por favor rellene todos los campos antes de completar la orden";
        }

        if (ItemsOrden.Count == 0)
        {
            return "Error: la orden de preparación debe contener al menos 1 producto";
        }

        // Palet cerrado: tiene que haber un pallet completo con exactamente lo pedido (todos sus SKU y cantidades).
        if (Modalidad == ModalidadEmpaquetado.PaletCerrado)
        {
            var depositoEntidad = Almacenes.DepositosAlmacen.Depositos.First(d => d.Nombre == DepositoSeleccionado.Nombre);
            var libres = PalletsLibres(codigoCliente, depositoEntidad.Codigo);
            if (!libres.Contains(Contenido(ItemsOrden.Select(i => (i.Producto.Sku, i.Cantidad)))))
            {
                return "Error: no hay un pallet completo con exactamente los productos y cantidades de la orden. "
                    + "Pida el contenido completo de un pallet (uno por orden) o elija Fulfillment." + Environment.NewLine
                    + (libres.Count == 0
                        ? "No hay pallets completos disponibles en este depósito."
                        : "Pallets disponibles:" + Environment.NewLine
                          + string.Join(Environment.NewLine, libres.Order().Select(l => "- " + l)));
            }
        }

        return null;
    }

    public List<string> RegistrarOrden()
    {
        var mensajes = new List<string>();

        foreach (ItemOrden item in ItemsOrden)
        {
            var mercaderia = MercaderiaDe(item.Producto);
            if (item.Producto.StockMinimoContratado != null
                && mercaderia.CantidadDisponible - item.Cantidad < item.Producto.StockMinimoContratado)
            {
                mensajes.Add($"Advertencia: El producto {item.Producto.Nombre} ha quedado por debajo del límite establecido, por favor generar un nuevo ingreso de este");
            }
        }

        // Se guarda la orden en Datos y lo pedido queda comprometido en el stock del cliente.
        // Los renglones guardan unidades en las dos modalidades.
        var clienteEntidad = Almacenes.ClientesAlmacen.Clientes.First(c => c.RazonSocial == NombreCliente);
        var depositoEntidad = Almacenes.DepositosAlmacen.Depositos.First(d => d.Nombre == DepositoSeleccionado!.Nombre);
        var ordenesEntidad = Almacenes.OrdenesPreparacionAlmacen.OrdenesPreparacion;
        var ordenEntidad = new Almacenes.OrdenPreparacionEntidad
        {
            Numero = ordenesEntidad.Count > 0 ? ordenesEntidad.Max(o => o.Numero) + 1 : 1,
            CodigoCliente = clienteEntidad.Codigo,
            CodigoDeposito = depositoEntidad.Codigo,
            Modalidad = Modalidad == ModalidadEmpaquetado.PaletCerrado
                ? Almacenes.ModalidadEmpaquetadoEnum.PaletCerrado
                : Almacenes.ModalidadEmpaquetadoEnum.Fulfillment,
            FechaRetiro = DateTime.SpecifyKind(FechaRetiro.Date, DateTimeKind.Unspecified),
            NombreDestinatario = RequiereDatosEtiquetado ? NombreDestinatario.Trim() : "",
            DireccionDestino = RequiereDatosEtiquetado ? DireccionDestino.Trim() : "",
            NombreTransportista = NombreTransportista.Trim(),
            DniTransportista = DniTransportista!.Value,
            EmpresaTransporte = EmpresaTransportista.Trim(),
            Estado = Almacenes.EstadoOrdenPreparacionEnum.Pendiente,
            OrdenSeleccionCumplida = false,
            RequiereDatosEtiquetado = RequiereDatosEtiquetado
        };

        foreach (ItemOrden item in ItemsOrden)
        {
            ordenEntidad.Renglones.Add(new Almacenes.RenglonOrdenPreparacion
            {
                Sku = item.Producto.Sku,
                Cantidad = item.Cantidad,
                Producto = item.Producto.Nombre
            });

            var mercaderia = Almacenes.MercaderiasAlmacen.Mercaderias.First(m => m.CodigoCliente == clienteEntidad.Codigo
                && m.CodigoDeposito == depositoEntidad.Codigo && m.Sku == item.Producto.Sku);
            mercaderia.CantidadComprometida += item.Cantidad;
            mercaderia.CantidadDisponible = mercaderia.CantidadFisica - mercaderia.CantidadComprometida;
        }

        ordenesEntidad.Add(ordenEntidad);
        Almacenes.OrdenesPreparacionAlmacen.Guardar();
        Almacenes.MercaderiasAlmacen.Guardar();

        // El stock que muestra la pantalla se vuelve a calcular: unidades disponibles.
        foreach (StockProducto stock in DepositoSeleccionado!.Stock)
        {
            var mercaderia = MercaderiaDe(stock.Producto);
            stock.UnidadesSueltas = mercaderia.CantidadDisponible;
        }

        mensajes.Add("Orden de preparación guardada con éxito");

        DepositoSeleccionado = null;
        Modalidad = null;
        ItemsOrden.Clear();
        FechaRetiro = DateTime.Today;
        NombreDestinatario = "";
        DireccionDestino = "";
        NombreTransportista = "";
        DniTransportista = null;
        EmpresaTransportista = "";

        return mensajes;
    }
}
