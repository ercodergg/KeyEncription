
using System;
using System.Text;
using DSMGen.ApplicationCore.CEN.DSM;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Criterion;
using NHibernate.Exceptions;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.Exceptions;
using DSMGen.ApplicationCore.IRepository.DSM;
using DSMGen.ApplicationCore.CP.DSM;
using DSMGen.Infraestructure.EN.DSM;


/*
 * Clase LineadPedido:
 *
 */

namespace DSMGen.Infraestructure.Repository.DSM
{
public partial class LineadPedidoRepository : BasicRepository, ILineadPedidoRepository
{
public LineadPedidoRepository() : base ()
{
}


public LineadPedidoRepository(GenericSessionCP sessionAux) : base (sessionAux)
{
}


public void setSessionCP (GenericSessionCP session)
{
        sessionInside = false;
        this.session = (ISession)session.CurrentSession;
}


public LineadPedidoEN ReadOIDDefault (int id
                                      )
{
        LineadPedidoEN lineadPedidoEN = null;

        try
        {
                SessionInitializeTransaction ();
                lineadPedidoEN = (LineadPedidoEN)session.Get (typeof(LineadPedidoNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return lineadPedidoEN;
}

public System.Collections.Generic.IList<LineadPedidoEN> ReadAllDefault (int first, int size)
{
        System.Collections.Generic.IList<LineadPedidoEN> result = null;
        try
        {
                using (ITransaction tx = session.BeginTransaction ())
                {
                        if (size > 0)
                                result = session.CreateCriteria (typeof(LineadPedidoNH)).
                                         SetFirstResult (first).SetMaxResults (size).List<LineadPedidoEN>();
                        else
                                result = session.CreateCriteria (typeof(LineadPedidoNH)).List<LineadPedidoEN>();
                }
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in LineadPedidoRepository.", ex);
        }

        return result;
}

// Modify default (Update all attributes of the class)

public void ModifyDefault (LineadPedidoEN lineadPedido)
{
        try
        {
                SessionInitializeTransaction ();
                LineadPedidoNH lineadPedidoNH = (LineadPedidoNH)session.Load (typeof(LineadPedidoNH), lineadPedido.Id);

                lineadPedidoNH.Cantidad = lineadPedido.Cantidad;


                lineadPedidoNH.Elemento = lineadPedido.Elemento;


                lineadPedidoNH.Importe = lineadPedido.Importe;



                session.Update (lineadPedidoNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in LineadPedidoRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}


public int New_ (LineadPedidoEN lineadPedido)
{
        LineadPedidoNH lineadPedidoNH = new LineadPedidoNH (lineadPedido);

        try
        {
                SessionInitializeTransaction ();
                if (lineadPedido.Articulo != null) {
                        // Argumento OID y no colección.
                        lineadPedidoNH
                        .Articulo = (DSMGen.ApplicationCore.EN.DSM.ArticuloEN)session.Load (typeof(DSMGen.ApplicationCore.EN.DSM.ArticuloEN), lineadPedido.Articulo.Id);

                        lineadPedidoNH.Articulo.LineadPedido
                        .Add (lineadPedidoNH);
                }
                if (lineadPedido.Pedido != null) {
                        // Argumento OID y no colección.
                        lineadPedidoNH
                        .Pedido = (DSMGen.ApplicationCore.EN.DSM.PedidoEN)session.Load (typeof(DSMGen.ApplicationCore.EN.DSM.PedidoEN), lineadPedido.Pedido.Id);

                        lineadPedidoNH.Pedido.LineadPedido
                        .Add (lineadPedidoNH);
                }

                session.Save (lineadPedidoNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in LineadPedidoRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return lineadPedidoNH.Id;
}

public void Modify (LineadPedidoEN lineadPedido)
{
        try
        {
                SessionInitializeTransaction ();
                LineadPedidoNH lineadPedidoNH = (LineadPedidoNH)session.Load (typeof(LineadPedidoNH), lineadPedido.Id);

                lineadPedidoNH.Cantidad = lineadPedido.Cantidad;


                lineadPedidoNH.Elemento = lineadPedido.Elemento;


                lineadPedidoNH.Importe = lineadPedido.Importe;

                session.Update (lineadPedidoNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in LineadPedidoRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}
public void Destroy (int id
                     )
{
        try
        {
                SessionInitializeTransaction ();
                LineadPedidoNH lineadPedidoNH = (LineadPedidoNH)session.Load (typeof(LineadPedidoNH), id);
                session.Delete (lineadPedidoNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in LineadPedidoRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}

//Sin e: ReadOID
//Con e: LineadPedidoEN
public LineadPedidoEN ReadOID (int id
                               )
{
        LineadPedidoEN lineadPedidoEN = null;

        try
        {
                SessionInitializeTransaction ();
                lineadPedidoEN = (LineadPedidoEN)session.Get (typeof(LineadPedidoNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return lineadPedidoEN;
}

public System.Collections.Generic.IList<LineadPedidoEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<LineadPedidoEN> result = null;
        try
        {
                SessionInitializeTransaction ();
                if (size > 0)
                        result = session.CreateCriteria (typeof(LineadPedidoNH)).
                                 SetFirstResult (first).SetMaxResults (size).List<LineadPedidoEN>();
                else
                        result = session.CreateCriteria (typeof(LineadPedidoNH)).List<LineadPedidoEN>();
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in LineadPedidoRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return result;
}
}
}
