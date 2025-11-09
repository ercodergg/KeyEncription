

using DSMGen.ApplicationCore.IRepository.DSM;
using DSMGen.Infraestructure.Repository.DSM;
using DSMGen.Infraestructure.CP;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSMGen.Infraestructure.Repository
{
public class UnitOfWorkRepository : GenericUnitOfWorkRepository
{
SessionCPNHibernate session;


public UnitOfWorkRepository(SessionCPNHibernate session)
{
        this.session = session;
}

public override IRestauranteRepository RestauranteRepository {
        get
        {
                this.restauranterepository = new RestauranteRepository ();
                this.restauranterepository.setSessionCP (session);
                return this.restauranterepository;
        }
}

public override IComentarioRepository ComentarioRepository {
        get
        {
                this.comentariorepository = new ComentarioRepository ();
                this.comentariorepository.setSessionCP (session);
                return this.comentariorepository;
        }
}

public override IUsuarioRepository UsuarioRepository {
        get
        {
                this.usuariorepository = new UsuarioRepository ();
                this.usuariorepository.setSessionCP (session);
                return this.usuariorepository;
        }
}

public override IArticuloRepository ArticuloRepository {
        get
        {
                this.articulorepository = new ArticuloRepository ();
                this.articulorepository.setSessionCP (session);
                return this.articulorepository;
        }
}

public override ICategoriaRepository CategoriaRepository {
        get
        {
                this.categoriarepository = new CategoriaRepository ();
                this.categoriarepository.setSessionCP (session);
                return this.categoriarepository;
        }
}

public override ILineadPedidoRepository LineadPedidoRepository {
        get
        {
                this.lineadpedidorepository = new LineadPedidoRepository ();
                this.lineadpedidorepository.setSessionCP (session);
                return this.lineadpedidorepository;
        }
}

public override IPedidoRepository PedidoRepository {
        get
        {
                this.pedidorepository = new PedidoRepository ();
                this.pedidorepository.setSessionCP (session);
                return this.pedidorepository;
        }
}
}
}

