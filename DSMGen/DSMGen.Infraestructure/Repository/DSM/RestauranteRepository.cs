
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
 * Clase Restaurante:
 *
 */

namespace DSMGen.Infraestructure.Repository.DSM
{
public partial class RestauranteRepository : BasicRepository, IRestauranteRepository
{
public RestauranteRepository() : base ()
{
}


public RestauranteRepository(GenericSessionCP sessionAux) : base (sessionAux)
{
}


public void setSessionCP (GenericSessionCP session)
{
        sessionInside = false;
        this.session = (ISession)session.CurrentSession;
}


public RestauranteEN ReadOIDDefault (int id
                                     )
{
        RestauranteEN restauranteEN = null;

        try
        {
                SessionInitializeTransaction ();
                restauranteEN = (RestauranteEN)session.Get (typeof(RestauranteNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return restauranteEN;
}

public System.Collections.Generic.IList<RestauranteEN> ReadAllDefault (int first, int size)
{
        System.Collections.Generic.IList<RestauranteEN> result = null;
        try
        {
                using (ITransaction tx = session.BeginTransaction ())
                {
                        if (size > 0)
                                result = session.CreateCriteria (typeof(RestauranteNH)).
                                         SetFirstResult (first).SetMaxResults (size).List<RestauranteEN>();
                        else
                                result = session.CreateCriteria (typeof(RestauranteNH)).List<RestauranteEN>();
                }
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in RestauranteRepository.", ex);
        }

        return result;
}

// Modify default (Update all attributes of the class)

public void ModifyDefault (RestauranteEN restaurante)
{
        try
        {
                SessionInitializeTransaction ();
                RestauranteNH restauranteNH = (RestauranteNH)session.Load (typeof(RestauranteNH), restaurante.Id);

                restauranteNH.Nombre = restaurante.Nombre;


                restauranteNH.Direccion = restaurante.Direccion;


                restauranteNH.TipoCocina = restaurante.TipoCocina;


                restauranteNH.CorreoElectronico = restaurante.CorreoElectronico;


                restauranteNH.Telefono = restaurante.Telefono;




                session.Update (restauranteNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in RestauranteRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}


public int New_ (RestauranteEN restaurante)
{
        RestauranteNH restauranteNH = new RestauranteNH (restaurante);

        try
        {
                SessionInitializeTransaction ();

                session.Save (restauranteNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in RestauranteRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return restauranteNH.Id;
}

public void Modify (RestauranteEN restaurante)
{
        try
        {
                SessionInitializeTransaction ();
                RestauranteNH restauranteNH = (RestauranteNH)session.Load (typeof(RestauranteNH), restaurante.Id);

                restauranteNH.Nombre = restaurante.Nombre;


                restauranteNH.Direccion = restaurante.Direccion;


                restauranteNH.TipoCocina = restaurante.TipoCocina;


                restauranteNH.CorreoElectronico = restaurante.CorreoElectronico;


                restauranteNH.Telefono = restaurante.Telefono;

                session.Update (restauranteNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in RestauranteRepository.", ex);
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
                RestauranteNH restauranteNH = (RestauranteNH)session.Load (typeof(RestauranteNH), id);
                session.Delete (restauranteNH);
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in RestauranteRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }
}

//Sin e: ReadOID
//Con e: RestauranteEN
public RestauranteEN ReadOID (int id
                              )
{
        RestauranteEN restauranteEN = null;

        try
        {
                SessionInitializeTransaction ();
                restauranteEN = (RestauranteEN)session.Get (typeof(RestauranteNH), id);
                SessionCommit ();
        }

        catch (Exception) {
        }


        finally
        {
                SessionClose ();
        }

        return restauranteEN;
}

public System.Collections.Generic.IList<RestauranteEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<RestauranteEN> result = null;
        try
        {
                SessionInitializeTransaction ();
                if (size > 0)
                        result = session.CreateCriteria (typeof(RestauranteNH)).
                                 SetFirstResult (first).SetMaxResults (size).List<RestauranteEN>();
                else
                        result = session.CreateCriteria (typeof(RestauranteNH)).List<RestauranteEN>();
                SessionCommit ();
        }

        catch (Exception ex) {
                SessionRollBack ();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                        throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException ("Error in RestauranteRepository.", ex);
        }


        finally
        {
                SessionClose ();
        }

        return result;
}
}
}
