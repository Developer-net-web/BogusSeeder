
"use strict";

//#region SMART ADMIN - VENTAS

//#region Selectors

const formVentaSeeder = $("#formVentaSeeder");
const cantidadVentas = $("#cantidadVentas");
const fechaDesde = $("#fechaDesde");
const fechaHasta = $("#fechaHasta");

const btnVistaPrevia = $("#btnVistaPrevia");
const btnGenerarVentas = $("#btnGenerarVentas");

const tablaVentas = $("#tablaVentas");
const totalPreview = $("#totalPreview");

//#endregion

//#region Variables

let inicializado = false;
let ventasPreview = [];

//#endregion

//#region API Endpoints

const endpoints = {
    vistaPrevia: "/Home/VistaPreviaVentas",
    generar: "/Home/GenerarVentas"
};

//#endregion

//#region Obtener Datos Formulario

const obtenerParametros = () => ({
    cantidad: parseInt(cantidadVentas.val(), 10),
    fechaDesde: fechaDesde.val(),
    fechaHasta: fechaHasta.val()
});

//#endregion

//#region CRUD

const generarVistaPrevia = async (datos) => {
    try {
        btnVistaPrevia.prop("disabled", true);
        btnGenerarVentas.prop("disabled", true);

        const respuesta = await $.ajax({
            url: endpoints.vistaPrevia,
            type: "POST",
            data: datos,
            headers: {
                RequestVerificationToken: formVentaSeeder
                    .find("input[name='__RequestVerificationToken']")
                    .val()
            }
        });

        if (respuesta.success) {
            ventasPreview = respuesta.data;

            mostrarVistaPrevia(ventasPreview);

            btnGenerarVentas.prop("disabled", ventasPreview.length === 0);
        }

    } catch (error) {
        const mensaje = error.responseJSON?.message
            || "Ocurrió un error al generar la vista previa.";

        alert(mensaje);

    } finally {
        btnVistaPrevia.prop("disabled", false);
    }
};

const generarVentas = async () => {
    try {
        btnGenerarVentas.prop("disabled", true);

        const respuesta = await $.ajax({
            url: endpoints.generar,
            type: "POST",
            data: JSON.stringify(ventasPreview),
            contentType: "application/json; charset=utf-8",
            headers: {
                RequestVerificationToken: formVentaSeeder
                    .find("input[name='__RequestVerificationToken']")
                    .val()
            }
        });

        if (respuesta.success) {
            alert(respuesta.message || "Ventas generadas correctamente.");

            limpiarVistaPrevia();
        }

    } catch (error) {
        const mensaje = error.responseJSON?.message
            || "Ocurrió un error al guardar las ventas.";

        alert(mensaje);

    } finally {
        btnGenerarVentas.prop("disabled", ventasPreview.length === 0);
    }
};

//#endregion

//#region Vista Previa

const mostrarVistaPrevia = (ventas) => {
    tablaVentas.empty();

    if (!ventas.length) {
        tablaVentas.html(`
            <tr>
                <td colspan="5" class="text-center">
                    No se generaron registros.
                </td>
            </tr>
        `);

        totalPreview.text("0 registros");
        return;
    }

    ventas.forEach(venta => {
        const fila = $("<tr>");

        fila.append($("<td>").text(venta.usuarioId));
        fila.append($("<td>").text(venta.productoId));
        fila.append($("<td>").text(venta.cantidad));
        fila.append($("<td>").text(
            Number(venta.precioUnitario).toLocaleString("es-MX", {
                style: "currency",
                currency: "MXN"
            })
        ));
        fila.append($("<td>").text(
            new Date(venta.fechaVenta).toLocaleString("es-MX")
        ));

        tablaVentas.append(fila);
    });

    totalPreview.text(`${ventas.length} registros`);
};

const limpiarVistaPrevia = () => {
    ventasPreview = [];
    tablaVentas.empty();
    totalPreview.text("0 registros");
    btnGenerarVentas.prop("disabled", true);
};

//#endregion

//#region Validaciones

const validarFormulario = () => {
    const datos = obtenerParametros();

    if (!Number.isInteger(datos.cantidad) ||
        datos.cantidad < 1 ||
        datos.cantidad > 10000) {
        alert("La cantidad de ventas debe estar entre 1 y 10,000.");
        cantidadVentas.trigger("focus");
        return false;
    }

    if (!datos.fechaDesde) {
        alert("Selecciona la fecha inicial.");
        fechaDesde.trigger("focus");
        return false;
    }

    if (!datos.fechaHasta) {
        alert("Selecciona la fecha final.");
        fechaHasta.trigger("focus");
        return false;
    }

    if (datos.fechaDesde > datos.fechaHasta) {
        alert("La fecha inicial no puede ser mayor que la fecha final.");
        fechaDesde.trigger("focus");
        return false;
    }

    return true;
};

//#endregion

//#region Eventos

const registrarEventos = () => {

    btnVistaPrevia.on("click", async () => {
        if (!formVentaSeeder[0].reportValidity()) return;
        if (!validarFormulario()) return;

        await generarVistaPrevia(obtenerParametros());
    });

    formVentaSeeder.on("submit", async (e) => {
        e.preventDefault();

        if (!ventasPreview.length) {
            alert("Primero debes generar una vista previa de las ventas.");
            return;
        }

        const confirmar = confirm(
            `¿Deseas insertar las ${ventasPreview.length} ventas mostradas en la vista previa?`
        );

        if (!confirmar) return;

        await generarVentas();
    });

    formVentaSeeder.on("input change", "input, select", () => {
        limpiarVistaPrevia();
    });

};

//#endregion

//#region Inicialización

const obtenerFechaLocal = (fecha) => {
    const anio = fecha.getFullYear();
    const mes = String(fecha.getMonth() + 1).padStart(2, "0");
    const dia = String(fecha.getDate()).padStart(2, "0");

    return `${anio}-${mes}-${dia}`;
};

const inicializarFechas = () => {
    const hoy = new Date();
    const primerDiaMes = new Date(hoy.getFullYear(), hoy.getMonth(), 1);

    fechaDesde.val(obtenerFechaLocal(primerDiaMes));
    fechaHasta.val(obtenerFechaLocal(hoy));
};

const inicializar = () => {
    if (inicializado) return;

    inicializado = true;

    inicializarFechas();
    limpiarVistaPrevia();
    registrarEventos();
};

$(document).ready(inicializar);

//#endregion

//#endregion
