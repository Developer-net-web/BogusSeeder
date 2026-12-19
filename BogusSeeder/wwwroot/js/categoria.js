
"use strict";

//#region SMART ADMIN - CATEGORIAS

//#region Selectors

const formCategoriaSeeder = $("#formCategoriaSeeder");
const cantidadCategorias = $("#cantidadCategorias");
const localeCategoria = $("#localeCategoria");

const btnVistaPrevia = $("#btnVistaPrevia");
const btnGenerarCategorias = $("#btnGenerarCategorias");

const tablaCategorias = $("#tablaCategorias");
const totalPreview = $("#totalPreview");

//#endregion

//#region Variables

let inicializado = false;
let categoriasPreview = [];

//#endregion

//#region API Endpoints

const endpoints = {
    vistaPrevia: "/Home/VistaPreviaCategorias",
    generar: "/Home/GenerarCategorias"
};

//#endregion

//#region Obtener Datos Formulario

const obtenerParametros = () => ({
    cantidad: parseInt(cantidadCategorias.val(), 10),
    locale: localeCategoria.val()
});

//#endregion

//#region CRUD

const generarVistaPrevia = async (datos) => {
    try {
        btnVistaPrevia.prop("disabled", true);
        btnGenerarCategorias.prop("disabled", true);

        const respuesta = await $.ajax({
            url: endpoints.vistaPrevia,
            type: "POST",
            data: datos,
            headers: {
                RequestVerificationToken: formCategoriaSeeder
                    .find("input[name='__RequestVerificationToken']")
                    .val()
            }
        });

        if (respuesta.success) {
            categoriasPreview = respuesta.data;

            mostrarVistaPrevia(categoriasPreview);

            btnGenerarCategorias.prop(
                "disabled",
                categoriasPreview.length === 0
            );
        }

    } catch (error) {
        const mensaje = error.responseJSON?.message
            || "Ocurrió un error al generar la vista previa.";

        alert(mensaje);

    } finally {
        btnVistaPrevia.prop("disabled", false);
        btnGenerarCategorias.prop("disabled", categoriasPreview.length === 0);
    }
};

const generarCategorias = async () => {
    try {
        btnGenerarCategorias.prop("disabled", true);

        const respuesta = await $.ajax({
            url: endpoints.generar,
            type: "POST",
            data: JSON.stringify(categoriasPreview),
            contentType: "application/json; charset=utf-8",
            headers: {
                RequestVerificationToken: formCategoriaSeeder
                    .find("input[name='__RequestVerificationToken']")
                    .val()
            }
        });

        if (respuesta.success) {
            alert(respuesta.message || "Categorías guardadas correctamente.");
            limpiarVistaPrevia();
        }

    } catch (error) {
        const mensaje = error.responseJSON?.message
            || "Ocurrió un error al guardar las categorías.";

        alert(mensaje);

    } finally {
        btnGenerarCategorias.prop("disabled", categoriasPreview.length === 0);
    }
};

//#endregion

//#region Vista Previa

const mostrarVistaPrevia = (categorias) => {
    tablaCategorias.empty();

    if (!categorias.length) {
        tablaCategorias.html(`
            <tr>
                <td colspan="3" class="text-center">
                    No se generaron registros.
                </td>
            </tr>
        `);

        totalPreview.text("0 registros");
        return;
    }

    categorias.forEach(categoria => {
        const estado = categoria.activa
            ? '<span class="badge bg-success">Activa</span>'
            : '<span class="badge bg-secondary">Inactiva</span>';

        const fila = $("<tr>");

        fila.append($("<td>").text(categoria.nombre));
        fila.append($("<td>").text(categoria.descripcion));
        fila.append($("<td>").html(estado));

        tablaCategorias.append(fila);
    });

    totalPreview.text(`${categorias.length} registros`);
};

const limpiarVistaPrevia = () => {
    categoriasPreview = [];

    tablaCategorias.html(`
        <tr>
            <td colspan="3" class="text-center">
                Genera una vista previa para consultar las categorías.
            </td>
        </tr>
    `);

    totalPreview.text("0 registros");
    btnGenerarCategorias.prop("disabled", true);
};

//#endregion

//#region Validaciones

const validarFormulario = () => {
    const datos = obtenerParametros();

    if (!Number.isInteger(datos.cantidad) ||
        datos.cantidad < 1 ||
        datos.cantidad > 10) {
        alert("La cantidad debe estar entre 1 y 10.");
        cantidadCategorias.trigger("focus");
        return false;
    }

    if (!datos.locale) {
        alert("Selecciona una configuración regional.");
        localeCategoria.trigger("focus");
        return false;
    }

    return true;
};

//#endregion

//#region Eventos

const registrarEventos = () => {

    btnVistaPrevia.on("click", async () => {
        if (!formCategoriaSeeder[0].reportValidity()) return;
        if (!validarFormulario()) return;

        await generarVistaPrevia(obtenerParametros());
    });

    formCategoriaSeeder.on("submit", async (e) => {
        e.preventDefault();

        if (!categoriasPreview.length) {
            alert("Primero debes generar una vista previa de las categorías.");
            return;
        }

        const confirmar = confirm(
            `¿Deseas insertar las ${categoriasPreview.length} categorías mostradas en la vista previa?`
        );

        if (!confirmar) return;

        await generarCategorias();
    });

    formCategoriaSeeder.on("input change", "input, select", () => {
        limpiarVistaPrevia();
    });

};

//#endregion

//#region Inicialización

const inicializar = () => {
    if (inicializado) return;

    inicializado = true;

    limpiarVistaPrevia();
    registrarEventos();
};

$(document).ready(inicializar);

//#endregion

//#endregion
