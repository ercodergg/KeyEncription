

using System;
using System.Text;
using System.Collections.Generic;

using DSMGen.ApplicationCore.Exceptions;

using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


namespace DSMGen.ApplicationCore.CEN.DSM
{
/*
 *      Definition of the class PedidoCEN
 *
 */
public partial class PedidoCEN
{
private IPedidoRepository _IPedidoRepository;

public PedidoCEN(IPedidoRepository _IPedidoRepository)
{
        this._IPedidoRepository = _IPedidoRepository;
}

public IPedidoRepository get_IPedidoRepository ()
{
        return this._IPedidoRepository;
}

public int New_ (float p_precio, Nullable<DateTime> p_fechaCreacion, string p_direccionEntrega, DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum p_estado, int p_restaurante, int p_usuario_0)
{
        PedidoEN pedidoEN = null;
        int oid;

        //Initialized PedidoEN
        pedidoEN = new PedidoEN ();
        pedidoEN.Precio = p_precio;

        pedidoEN.FechaCreacion = p_fechaCreacion;

        pedidoEN.DireccionEntrega = p_direccionEntrega;

        pedidoEN.Estado = p_estado;


        if (p_restaurante != -1) {
                // El argumento p_restaurante -> Property restaurante es oid = false
                // Lista de oids id
                pedidoEN.Restaurante = new DSMGen.ApplicationCore.EN.DSM.RestauranteEN ();
                pedidoEN.Restaurante.Id = p_restaurante;
        }


        if (p_usuario_0 != -1) {
                // El argumento p_usuario_0 -> Property usuario_0 es oid = false
                // Lista de oids id
                pedidoEN.Usuario_0 = new DSMGen.ApplicationCore.EN.DSM.UsuarioEN ();
                pedidoEN.Usuario_0.Dni = p_usuario_0;
        }



        oid = _IPedidoRepository.New_ (pedidoEN);
        return oid;
}

public void Modify (int p_Pedido_OID, float p_precio, Nullable<DateTime> p_fechaCreacion, string p_direccionEntrega, DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum p_estado)
{
        PedidoEN pedidoEN = null;

        //Initialized PedidoEN
        pedidoEN = new PedidoEN ();
        pedidoEN.Id = p_Pedido_OID;
        pedidoEN.Precio = p_precio;
        pedidoEN.FechaCreacion = p_fechaCreacion;
        pedidoEN.DireccionEntrega = p_direccionEntrega;
        pedidoEN.Estado = p_estado;
        //Call to PedidoRepository

        _IPedidoRepository.Modify (pedidoEN);
}


public void Destroy (int id
                     )
{
        _IPedidoRepository.Destroy (id);
}

public PedidoEN ReadOID (int id
                   )
{
        PedidoEN pedidoEN = null;

        pedidoEN = _IPedidoRepository.ReadOID (id);
        return pedidoEN;
}

public System.Collections.Generic.IList<PedidoEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<PedidoEN> list = null;

        list = _IPedidoRepository.ReadAll (first, size);
        return list;
}
public System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> GetPedidosUsu (int p_dni)
{
        return _IPedidoRepository.GetPedidosUsu (p_dni);
}
public System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> GetEstadoPedido (DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum ? p_estado)
{
        return _IPedidoRepository.GetEstadoPedido (p_estado);
}
}


}
