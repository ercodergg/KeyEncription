

using System;
using System.Text;
using System.Collections.Generic;

using DSMGen.ApplicationCore.Exceptions;

using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


namespace DSMGen.ApplicationCore.CEN.DSM
{
/*
 *      Definition of the class LineadPedidoCEN
 *
 */
public partial class LineadPedidoCEN
{
private ILineadPedidoRepository _ILineadPedidoRepository;

public LineadPedidoCEN(ILineadPedidoRepository _ILineadPedidoRepository)
{
        this._ILineadPedidoRepository = _ILineadPedidoRepository;
}

public ILineadPedidoRepository get_ILineadPedidoRepository ()
{
        return this._ILineadPedidoRepository;
}

public int New_ (int p_cantidad, string p_elemento, int p_importe, int p_articulo, int p_pedido)
{
        LineadPedidoEN lineadPedidoEN = null;
        int oid;

        //Initialized LineadPedidoEN
        lineadPedidoEN = new LineadPedidoEN ();
        lineadPedidoEN.Cantidad = p_cantidad;

        lineadPedidoEN.Elemento = p_elemento;

        lineadPedidoEN.Importe = p_importe;


        if (p_articulo != -1) {
                // El argumento p_articulo -> Property articulo es oid = false
                // Lista de oids id
                lineadPedidoEN.Articulo = new DSMGen.ApplicationCore.EN.DSM.ArticuloEN ();
                lineadPedidoEN.Articulo.Id = p_articulo;
        }


        if (p_pedido != -1) {
                // El argumento p_pedido -> Property pedido es oid = false
                // Lista de oids id
                lineadPedidoEN.Pedido = new DSMGen.ApplicationCore.EN.DSM.PedidoEN ();
                lineadPedidoEN.Pedido.Id = p_pedido;
        }



        oid = _ILineadPedidoRepository.New_ (lineadPedidoEN);
        return oid;
}

public void Modify (int p_LineadPedido_OID, int p_cantidad, string p_elemento, int p_importe)
{
        LineadPedidoEN lineadPedidoEN = null;

        //Initialized LineadPedidoEN
        lineadPedidoEN = new LineadPedidoEN ();
        lineadPedidoEN.Id = p_LineadPedido_OID;
        lineadPedidoEN.Cantidad = p_cantidad;
        lineadPedidoEN.Elemento = p_elemento;
        lineadPedidoEN.Importe = p_importe;
        //Call to LineadPedidoRepository

        _ILineadPedidoRepository.Modify (lineadPedidoEN);
}

public void Destroy (int id
                     )
{
        _ILineadPedidoRepository.Destroy (id);
}

public LineadPedidoEN ReadOID (int id
                               )
{
        LineadPedidoEN lineadPedidoEN = null;

        lineadPedidoEN = _ILineadPedidoRepository.ReadOID (id);
        return lineadPedidoEN;
}

public System.Collections.Generic.IList<LineadPedidoEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<LineadPedidoEN> list = null;

        list = _ILineadPedidoRepository.ReadAll (first, size);
        return list;
}
}
}
