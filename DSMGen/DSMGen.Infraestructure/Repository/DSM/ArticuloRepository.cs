using System;
using System.Collections.Generic;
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

namespace DSMGen.Infraestructure.Repository.DSM
{
    public partial class ArticuloRepository : BasicRepository, IArticuloRepository
    {
        public ArticuloRepository() : base() { }

        public ArticuloRepository(GenericSessionCP sessionAux) : base(sessionAux) { }

        public void setSessionCP(GenericSessionCP session)
        {
            sessionInside = false;
            this.session = (ISession)session.CurrentSession;
        }

        public ArticuloEN ReadOIDDefault(int id)
        {
            ArticuloEN articuloEN = null;

            try
            {
                SessionInitializeTransaction();
                articuloEN = (ArticuloEN)session.Get(typeof(ArticuloNH), id);
                SessionCommit();
            }
            catch (Exception)
            {
                // Agregar manejo de excepciones según sea necesario
            }
            finally
            {
                SessionClose();
            }

            return articuloEN;
        }

        public IList<ArticuloEN> ReadAllDefault(int first, int size)
        {
            IList<ArticuloEN> result = null;
            try
            {
                using (ITransaction tx = session.BeginTransaction())
                {
                    if (size > 0)
                        result = session.CreateCriteria(typeof(ArticuloNH))
                                        .SetFirstResult(first)
                                        .SetMaxResults(size)
                                        .List<ArticuloEN>();
                    else
                        result = session.CreateCriteria(typeof(ArticuloNH)).List<ArticuloEN>();
                }
            }
            catch (Exception ex)
            {
                SessionRollBack();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                    throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException("Error in ArticuloRepository.", ex);
            }
            finally
            {
                SessionClose();
            }

            return result;
        }

        public void ModifyDefault(ArticuloEN articulo)
        {
            try
            {
                SessionInitializeTransaction();
                ArticuloNH articuloNH = (ArticuloNH)session.Load(typeof(ArticuloNH), articulo.Id);

                articuloNH.Nombre = articulo.Nombre;
                articuloNH.Descripcion = articulo.Descripcion;
                articuloNH.Pvp = articulo.Pvp;
                articuloNH.Foto = articulo.Foto;  // Asegurarte de que Foto esté correctamente asignada

                session.Update(articuloNH);
                SessionCommit();
            }
            catch (Exception ex)
            {
                SessionRollBack();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                    throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException("Error in ArticuloRepository.", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        public int New_(ArticuloEN articulo)
        {
            ArticuloNH articuloNH = new ArticuloNH(articulo);

            try
            {
                SessionInitializeTransaction();

                if (articulo.Restaurante != null)
                {
                    var restaurante = session.Get<DSMGen.ApplicationCore.EN.DSM.RestauranteEN>(articulo.Restaurante.Id);
                    if (restaurante != null)
                    {
                        articuloNH.Restaurante = restaurante;
                        restaurante.Articulo.Add(articuloNH);
                    }
                    else
                    {
                        throw new DataLayerException("El restaurante especificado no existe en la base de datos.");
                    }
                }


                if (articulo.Categoria != null)
                {
                    articuloNH.Categoria = (DSMGen.ApplicationCore.EN.DSM.CategoriaEN)session.Load(typeof(DSMGen.ApplicationCore.EN.DSM.CategoriaEN), articulo.Categoria.Id);
                    articuloNH.Categoria.Articulo.Add(articuloNH);
                }

                // Se asegura de que la propiedad Foto también se guarde si se establece.
                articuloNH.Foto = articulo.Foto;

                session.Save(articuloNH);
                SessionCommit();
            }
            catch (Exception ex)
            {
                SessionRollBack();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                    throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException("Error in ArticuloRepository.", ex);
            }
            finally
            {
                SessionClose();
            }

            return articuloNH.Id;
        }

        public void Modify(ArticuloEN articulo)
        {
            try
            {
                SessionInitializeTransaction();
                ArticuloNH articuloNH = (ArticuloNH)session.Load(typeof(ArticuloNH), articulo.Id);

                articuloNH.Nombre = articulo.Nombre;
                articuloNH.Descripcion = articulo.Descripcion;
                articuloNH.Pvp = articulo.Pvp;
                articuloNH.Foto = articulo.Foto;  // Asegúrate de actualizar la propiedad Foto

                session.Update(articuloNH);
                SessionCommit();
            }
            catch (Exception ex)
            {
                SessionRollBack();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                    throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException("Error in ArticuloRepository.", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        public void Destroy(int id)
        {
            try
            {
                SessionInitializeTransaction();
                ArticuloNH articuloNH = (ArticuloNH)session.Load(typeof(ArticuloNH), id);
                session.Delete(articuloNH);
                SessionCommit();
            }
            catch (Exception ex)
            {
                SessionRollBack();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                    throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException("Error in ArticuloRepository.", ex);
            }
            finally
            {
                SessionClose();
            }
        }

        public ArticuloEN ReadOID(int id)
        {
            ArticuloEN articuloEN = null;

            try
            {
                SessionInitializeTransaction();
                articuloEN = (ArticuloEN)session.Get(typeof(ArticuloNH), id);
                SessionCommit();
            }
            catch (Exception)
            {
                // Agregar manejo de excepciones según sea necesario
            }
            finally
            {
                SessionClose();
            }

            return articuloEN;
        }

        public IList<ArticuloEN> ReadAll(int first, int size)
        {
            IList<ArticuloEN> result = null;
            try
            {
                SessionInitializeTransaction();
                if (size > 0)
                    result = session.CreateCriteria(typeof(ArticuloNH))
                                    .SetFirstResult(first)
                                    .SetMaxResults(size)
                                    .List<ArticuloEN>();
                else
                    result = session.CreateCriteria(typeof(ArticuloNH)).List<ArticuloEN>();
                SessionCommit();
            }
            catch (Exception ex)
            {
                SessionRollBack();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                    throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException("Error in ArticuloRepository.", ex);
            }
            finally
            {
                SessionClose();
            }

            return result;
        }

        public IList<ArticuloEN> GetArticlesByRestaurant(int p_id)
        {
            IList<ArticuloEN> result;
            try
            {
                SessionInitializeTransaction();
                IQuery query = (IQuery)session.GetNamedQuery("ArticuloNHgetArticlesByRestaurantHQL");
                query.SetParameter("p_id", p_id);

                result = query.List<ArticuloEN>();
                SessionCommit();
            }
            catch (Exception ex)
            {
                SessionRollBack();
                if (ex is DSMGen.ApplicationCore.Exceptions.ModelException)
                    throw;
                else throw new DSMGen.ApplicationCore.Exceptions.DataLayerException("Error in ArticuloRepository.", ex);
            }
            finally
            {
                SessionClose();
            }

            return result;
        }
    }
}
