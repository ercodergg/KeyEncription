
using System;
using System.Collections.Generic;
using System.Text;

namespace DSMGen.ApplicationCore.IRepository.DSM
{
public abstract class GenericUnitOfWorkRepository
{
protected IRestauranteRepository restauranterepository;
protected IComentarioRepository comentariorepository;
protected IUsuarioRepository usuariorepository;
protected IArticuloRepository articulorepository;
protected ICategoriaRepository categoriarepository;
protected ILineadPedidoRepository lineadpedidorepository;
protected IPedidoRepository pedidorepository;


public abstract IRestauranteRepository RestauranteRepository {
        get;
}
public abstract IComentarioRepository ComentarioRepository {
        get;
}
public abstract IUsuarioRepository UsuarioRepository {
        get;
}
public abstract IArticuloRepository ArticuloRepository {
        get;
}
public abstract ICategoriaRepository CategoriaRepository {
        get;
}
public abstract ILineadPedidoRepository LineadPedidoRepository {
        get;
}
public abstract IPedidoRepository PedidoRepository {
        get;
}
}
}
