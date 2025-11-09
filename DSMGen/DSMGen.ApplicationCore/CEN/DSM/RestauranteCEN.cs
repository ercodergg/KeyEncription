

using System;
using System.Text;
using System.Collections.Generic;

using DSMGen.ApplicationCore.Exceptions;

using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


namespace DSMGen.ApplicationCore.CEN.DSM
{
/*
 *      Definition of the class RestauranteCEN
 *
 */
public partial class RestauranteCEN
{
private IRestauranteRepository _IRestauranteRepository;

public RestauranteCEN(IRestauranteRepository _IRestauranteRepository)
{
        this._IRestauranteRepository = _IRestauranteRepository;
}

public IRestauranteRepository get_IRestauranteRepository ()
{
        return this._IRestauranteRepository;
}

public int New_ (string p_nombre, string p_direccion, string p_tipoCocina, string p_correoElectronico, int p_telefono)
{
        RestauranteEN restauranteEN = null;
        int oid;

        //Initialized RestauranteEN
        restauranteEN = new RestauranteEN ();
        restauranteEN.Nombre = p_nombre;

        restauranteEN.Direccion = p_direccion;

        restauranteEN.TipoCocina = p_tipoCocina;

        restauranteEN.CorreoElectronico = p_correoElectronico;

        restauranteEN.Telefono = p_telefono;



        oid = _IRestauranteRepository.New_ (restauranteEN);
        return oid;
}

public void Modify (int p_Restaurante_OID, string p_nombre, string p_direccion, string p_tipoCocina, string p_correoElectronico, int p_telefono)
{
        RestauranteEN restauranteEN = null;

        //Initialized RestauranteEN
        restauranteEN = new RestauranteEN ();
        restauranteEN.Id = p_Restaurante_OID;
        restauranteEN.Nombre = p_nombre;
        restauranteEN.Direccion = p_direccion;
        restauranteEN.TipoCocina = p_tipoCocina;
        restauranteEN.CorreoElectronico = p_correoElectronico;
        restauranteEN.Telefono = p_telefono;
        //Call to RestauranteRepository

        _IRestauranteRepository.Modify (restauranteEN);
}

public void Destroy (int id
                     )
{
        _IRestauranteRepository.Destroy (id);
}

public RestauranteEN ReadOID (int id
                              )
{
        RestauranteEN restauranteEN = null;

        restauranteEN = _IRestauranteRepository.ReadOID (id);
        return restauranteEN;
}

public System.Collections.Generic.IList<RestauranteEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<RestauranteEN> list = null;

        list = _IRestauranteRepository.ReadAll (first, size);
        return list;
}
}
}
