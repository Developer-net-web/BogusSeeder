
"use strict";

//#region SMART ADMIN - PRODUCTOS

//#region Selectors

const formProductoSeeder = $("#formProductoSeeder");
const cantidadProductos = $("#cantidadProductos");
const categoriaProducto = $("#categoriaProducto");
const precioMinimo = $("#precioMinimo");
const precioMaximo = $("#precioMaximo");

const btnVistaPrevia = $("#btnVistaPrevia");
const btnGenerarProductos = $("#btnGenerarProductos");

const tablaProductos = $("#tablaProductos");
const totalPreview = $("#totalPreview");

//#endregion

//#region Variables

let inicializado = false;
let productosPreview = [];

//#endregion

//#region API Endpoints

const endpoints = {
    categorias: "/Home/ObtenerCategorias",
    vistaPrevia: "/Home/VistaPreviaProductos",
    generar: "/Home/GenerarProductos"
};

//#endregion

//#region Obtener Datos Formulario

const obtenerParametros = () => ({
    cantidad: parseInt(cantidadProductos.val(), 10),
    categoriaId: categoriaProducto.val() || null,
    precioMinimo: parseFloat(precioMinimo.val()),
    precioMaximo: parseFloat(precioMaximo.val())
});

//#endregion

//#region CRUD

const cargarCategorias = async () => {
    try {
        const respuesta = await $.get(endpoints.categorias);

        categoriaProducto.empty();

        categoriaProducto.append(
            $("<option>", {
                value: "",
                text: "Todas las categorías"
            })
        );

        respuesta.forEach(categoria => {
            categoriaProducto.append(
                $("<option>", {
                    value: categoria.id,
                    text: categoria.nombre
                })
            );
        });

    } catch (error) {
        alert("No fue posible cargar las categorías.");
    }
};

const generarVistaPrevia = async (datos) => {
    try {
        btnVistaPrevia.prop("disabled", true);
        btnGenerarProductos.prop("disabled", true);

        const respuesta = await $.ajax({
            url: endpoints.vistaPrevia,
            type: "POST",
            data: datos,
            headers: {
                RequestVerificationToken: formProductoSeeder
                    .find("input[name='__RequestVerificationToken']")
                    .val()
            }
        });

        if (respuesta.success) {
            productosPreview = respuesta.data;

            mostrarVistaPrevia(productosPreview);

            btnGenerarProductos.prop(
                "disabled",
                productosPreview.length === 0
            );
        }

    } catch (error) {
        const mensaje = error.responseJSON?.message
            || "Ocurrió un error al generar la vista previa.";

        alert(mensaje);

    } finally {
        btnVistaPrevia.prop("disabled", false);
    }
};

const generarProductos = async () => {
    try {
        btnGenerarProductos.prop("disabled", true);

        const respuesta = await $.ajax({
            url: endpoints.generar,
            type: "POST",
            data: JSON.stringify(productosPreview),
            contentType: "application/json; charset=utf-8",
            headers: {
                RequestVerificationToken: formProductoSeeder
                    .find("input[name='__RequestVerificationToken']")
                    .val()
            }
        });

        if (respuesta.success) {
            alert(respuesta.message || "Productos generados correctamente.");

            limpiarVistaPrevia();
        }

    } catch (error) {
        const mensaje = error.responseJSON?.message
            || "Ocurrió un error al guardar los productos.";

        alert(mensaje);

    } finally {
        btnGenerarProductos.prop("disabled", productosPreview.length === 0);
    }
};

//#endregion

//#region Vista Previa

const mostrarVistaPrevia = (productos) => {
    tablaProductos.empty();

    if (!productos.length) {
        tablaProductos.html(`
            <tr>
                <td colspan="5" class="text-center">
                    No se generaron registros.
                </td>
            </tr>
        `);

        totalPreview.text("0 registros");
        return;
    }

    productos.forEach(producto => {
        const estado = producto.activo
            ? '<span class="badge bg-success">Activo</span>'
            : '<span class="badge bg-secondary">Inactivo</span>';

        const fila = $("<tr>");

        fila.append($("<td>").text(producto.nombre));
        fila.append($("<td>").text(
            Number(producto.precio).toLocaleString("es-MX", {
                style: "currency",
                currency: "MXN"
            })
        ));
        fila.append($("<td>").text(producto.stock));
        fila.append($("<td>").text(producto.categoriaId));
        fila.append($("<td>").html(estado));

        tablaProductos.append(fila);
    });

    totalPreview.text(`${productos.length} registros`);
};

const limpiarVistaPrevia = () => {
    productosPreview = [];
    tablaProductos.empty();
    totalPreview.text("0 registros");

    btnGenerarProductos.prop("disabled", true);
};

//#endregion

//#region Validaciones

const validarFormulario = () => {
    const datos = obtenerParametros();

    if (!Number.isInteger(datos.cantidad) ||
        datos.cantidad < 1 ||
        datos.cantidad > 10000) {
        alert("La cantidad debe estar entre 1 y 10,000.");
        cantidadProductos.trigger("focus");
        return false;
    }

    if (!Number.isFinite(datos.precioMinimo) ||
        datos.precioMinimo <= 0) {
        alert("Ingresa un precio mínimo válido.");
        precioMinimo.trigger("focus");
        return false;
    }

    if (!Number.isFinite(datos.precioMaximo) ||
        datos.precioMaximo <= 0 ||
        datos.precioMaximo < datos.precioMinimo) {
        alert("El precio máximo debe ser mayor o igual al precio mínimo.");
        precioMaximo.trigger("focus");
        return false;
    }

    return true;
};

//#endregion

//#region Eventos

const registrarEventos = () => {

    btnVistaPrevia.on("click", async () => {
        if (!formProductoSeeder[0].reportValidity()) return;
        if (!validarFormulario()) return;

        await generarVistaPrevia(obtenerParametros());
    });

    formProductoSeeder.on("submit", async (e) => {
        e.preventDefault();

        if (!productosPreview.length) {
            alert("Primero debes generar una vista previa de los productos.");
            return;
        }

        const confirmar = confirm(
            `¿Deseas insertar los ${productosPreview.length} productos mostrados en la vista previa?`
        );

        if (!confirmar) return;

        await generarProductos();
    });

    formProductoSeeder.on("input change", "input, select", () => {
        limpiarVistaPrevia();
    });

};

//#endregion

//#region Inicialización

const inicializar = async () => {
    if (inicializado) return;

    inicializado = true;

    limpiarVistaPrevia();
    registrarEventos();

    await cargarCategorias();
};

$(document).ready(inicializar);

//#endregion

//#endregion
