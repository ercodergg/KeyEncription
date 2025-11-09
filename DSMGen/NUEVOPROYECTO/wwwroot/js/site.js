// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Declaración de la cesta como un array vacío
let cesta = [];
let preciofinal = 0;
// Función para cargar la cesta desde localStorage
function cargarCesta() {
    const cestaGuardada = localStorage.getItem("cesta"); // Obtener el array almacenado
    const preciofinalGuardado = localStorage.getItem("preciofinal"); // Obtener el array almacenado
    if (cestaGuardada) {
        // Si existe, parsear el JSON a un array y asignarlo a `cesta`
        cesta = JSON.parse(cestaGuardada);
        preciofinal = JSON.parse(preciofinalGuardado);
        actualizarVistaPrecio(preciofinal);
    } else {
        console.log("No se encontró una cesta en localStorage. Iniciando una nueva.");
    }
}

// Función para guardar la cesta en localStorage
function guardarCesta() {
    localStorage.setItem("cesta", JSON.stringify(cesta)); // Convertir el array a JSON y almacenarlo
    console.log("Cesta guardada en localStorage:", cesta);
    localStorage.setItem("preciofinal", JSON.stringify(preciofinal)); // Convertir el array a JSON y almacenarlo
    console.log("Precio guardado en localStorage:", preciofinal);
}

// Función para añadir un elemento a la cesta
function añadirACesta(id, pvp) {
    if (id !== 0) { // Validar que el id no sea 0
        cesta.push(id); // Añadir el elemento al array
        // Asegurarse de sumar el precio con precisión y mantener dos decimales
        console.log("Este es pvp:"+pvp);
        parseFloat(pvp);
        parseFloat(preciofinal);
        preciofinal = parseFloat((preciofinal + pvp).toFixed(2));
        guardarCesta(); // Guardar la cesta actualizada en localStorage
        console.log("Elemento añadido a la cesta. Cesta actual:", cesta);
    } else {
        console.log("El ID no es válido. No se añadió a la cesta.");
    }
}

// Función para obtener la cesta actual
function getCesta() {
    return cesta;
}
function getPreciofinal() {
    return preciofinal;
}
// Función para vaciar la cesta (opcional)
function vaciarCesta() {
    cesta = []; // Vaciar el array
    preciofinal = 0;
    guardarCesta(); // Actualizar localStorage
    cargarCesta();
    window.location.href = "/Home/Cesta";
    console.log("Cesta vaciada.");
}
function actualizarVistaPrecio(s) {
    // Seleccionar el elemento con id="preciocesta"
    const precioCesta = document.getElementById("preciocesta");

    // Verificar si el elemento existe en el DOM
    if (precioCesta) {
        // Actualizar el contenido del texto
        precioCesta.textContent = `Precio: ${s}€`;
        console.log(`Precio actualizado a: ${s}€`);
    }
}
// Escucha de eventos para capturar cuando el usuario empieza a escribir
// Seleccionar el elemento con la clase "buscar"
const buscarElement = document.querySelector('.buscar');

// Verificar si el elemento existe
if (buscarElement) {
    buscarElement.addEventListener('input', function (event) {
        // Llamar a una función cada vez que el usuario escribe algo
        console.log('El usuario está escribiendo:', event.target.value);

        // Redirigir al index si no estamos en la URL correcta
        if (window.location.pathname !== "/Home/Index_R" && window.location.pathname !== "/Home/Restaurantes") {
            window.location.href = "/Home/Index";
            return; // Salir de la función para evitar continuar la ejecución
        }
    });
}
function aplicarFiltro(event) {
    const botonPulsado = event.target;
    const filtro = botonPulsado.textContent.toLowerCase().trim();

    // Seleccionar todos los elementos con la clase "card" que tienen un elemento <p> con el id "tipocomida"
    const elementos = document.querySelectorAll('.card p[id="tipocomida"]');

    // Si el botón ya está activado (tiene la clase "amarillo"), desactivar el filtro
    if (botonPulsado.classList.contains('amarillo')) {
        // Restaurar la visibilidad de todos los elementos
        elementos.forEach(elemento => elemento.closest('.card').style.display = '');
        // Cambiar la clase del botón pulsado a "white"
        botonPulsado.className = 'white';
        return;
    }

    // Restaurar la visibilidad de todos los elementos
    elementos.forEach(elemento => elemento.closest('.card').style.display = '');

    // Si el filtro está vacío, restaurar la visibilidad de todos los elementos y salir
    if (filtro === "") {
        return;
    }

    // Iterar sobre todos los elementos y aplicar la lógica de filtrado
    elementos.forEach(elemento => {
        const tipoComida = elemento.textContent.toLowerCase().trim();

        // Verificar si el texto del filtro está contenido en el tipo de comida
        if (tipoComida.includes(filtro)) {
            elemento.closest('.card').style.display = ''; // Mostrar el elemento
        } else {
            elemento.closest('.card').style.display = 'none'; // Ocultar el elemento
        }
    });

    // Cambiar la clase del botón pulsado a "amarillo" y los demás a "white"
    const botones = document.querySelectorAll('button[id="filtro"]');
    botones.forEach(boton => {
        if (boton === botonPulsado) {
            boton.className = 'amarillo';
        } else {
            boton.className = 'white';
        }
    });
}

// Agregar el evento de escucha a los botones de filtro cuando el documento esté completamente cargado
document.addEventListener('DOMContentLoaded', () => {
    const botonesFiltro = document.querySelectorAll('button[id="filtro"]');
    botonesFiltro.forEach(boton => {
        boton.addEventListener('click', aplicarFiltro);
    });
});

// Escucha de eventos para buscar elementos
document.querySelector('.buscar').addEventListener('keypress', function (event) {
    if (event.key === 'Enter') {
        event.preventDefault(); // Prevenir el envío predeterminado
        Buscar();
    }
});
function Buscar() {
    // Obtener el texto de búsqueda y normalizarlo (minúsculas, sin espacios extra)
    const textoBusqueda = document.querySelector('.buscar').value.toLowerCase().trim().replace(/\s+/g, ' ');

    // Seleccionar todos los elementos con la clase "card" que tienen un elemento <h2> con el id "nombre_item"
    const elementos = document.querySelectorAll('.card h2[id="nombre_item"]');

    // Si la búsqueda está vacía, restaurar la visibilidad de todos los elementos y salir
    if (textoBusqueda === "") {
        elementos.forEach(elemento => elemento.closest('.card').style.display = '');
        return;
    }

    // Función para buscar secuencias repetidas en una palabra
    function tieneSecuenciaRepetida(nombre, busqueda) {
        const regex = new RegExp(busqueda.split('').join('.*'), 'i'); // Crear una expresión regular dinámica
        return regex.test(nombre);
    }

    // Iterar sobre todos los elementos y aplicar la lógica de búsqueda
    elementos.forEach(elemento => {
        const nombre = elemento.textContent.toLowerCase().replace(/\s+/g, ' ');

        // Verificar si el texto de búsqueda o cualquier secuencia repetida está contenido en el nombre
        if (nombre.includes(textoBusqueda) || tieneSecuenciaRepetida(nombre, textoBusqueda)) {
            elemento.closest('.card').style.display = ''; // Mostrar el elemento
        } else {
            elemento.closest('.card').style.display = 'none'; // Ocultar el elemento
        }
    });
}

// Agregar el evento de escucha cuando el documento esté completamente cargado
document.addEventListener('DOMContentLoaded', () => {
    const searchInput = document.querySelector('.buscar');
    searchInput.addEventListener('input', Buscar); // Ejecutar la búsqueda en cada entrada de texto
});




// Ejecutar código una vez que el DOM esté cargado
document.addEventListener("DOMContentLoaded", function () {
    // Cargar la cesta desde localStorage al iniciar
    cargarCesta();

    // Obtener el atributo data-dni del body
    const dni = document.body.getAttribute("data-dni");

    // Si hay un valor en data-dni, lo almacenamos en localStorage
    if (dni) {
        localStorage.setItem("DNI", dni);
    }
    lcldni = localStorage.getItem("DNI", dni);
    console.log("localStorage dni:", lcldni);
// Si el dni es null, undefined o vacío y la ruta actual es Home/Index_R, redirigir a Home/Login
    if (!lcldni && window.location.pathname === "/Home/Index_R") {
        window.location.replace('/Home/Login');
    }

    // Llamada a la función para manejar otros aspectos del DNI
    getDniActual();
});


// Función para obtener el DNI actual
function getDniActual() {
    const dni = localStorage.getItem("DNI"); // Obtener el DNI almacenado
    console.log("DNI almacenado con get:", dni);

    // Verificar si el DNI existe en el localStorage
    if (!dni) {
        console.log("No se ha encontrado el DNI en el localStorage.");
        return;
    }

    // Obtener el enlace con el icono de usuario mediante la clase 'fa-user'
    const enlaceUsuario = document.querySelector("a i.fa-user")?.parentElement;

    if (enlaceUsuario) {
        // Obtener la URL base (sin parámetros) y añadir el DNI al final
        const baseUrl = enlaceUsuario.getAttribute("href").split('/')[0]; // Obtener solo la parte base de la URL (ej. "Home")

        // Crear la nueva URL con el formato deseado: /Home/Usuario/{dni}
        enlaceUsuario.setAttribute("href", `${baseUrl}Home/Usuario/${dni}`);
        console.log("Enlace actualizado:", enlaceUsuario);
    } else {
        console.log("No se ha encontrado el enlace del icono de usuario.");
    }
}

// Función para cerrar sesión
function Logout() {
    // Eliminar todas las cookies
    document.cookie.split(';').forEach(function (c) {
        document.cookie = c.trim().split('=')[0] + '=;expires=' + new Date().toUTCString() + ';path=/';
    });

    // Eliminar todos los datos del localStorage
    localStorage.clear();

    // Eliminar todos los datos del sessionStorage
    sessionStorage.clear();
    vaciarCesta();
    // Redirigir a Home/Index_R
    window.location.replace('/Home/Login');
}

