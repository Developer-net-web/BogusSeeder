
"use strict";

$(document).ready(function () {

    //#region Selectores

    const formulario = $("#formUsuarioSeeder");
    const tabla = $("#tablaUsuarios");
    const totalPreview = $("#totalPreview");

    const btnVistaPrevia = $("#btnVistaPrevia");
    const btnGenerar = $("#btnGenerar");

    const token = formulario
        .find('input[name="__RequestVerificationToken"]')
        .val();

    //#endregion

    //#region Variables

    let usuariosPreview = [];

    //#endregion

    //#region Obtener parámetros

    function obtenerParametros() {
        return {
            cantidad: Number($("#cantidad").val()),
            locale: $("#locale").val(),
            antiguedad: Number($("#antiguedad").val()),
            estado: $('input[name="estado"]:checked').val()
        };
    }

    //#endregion

    //#region Vista previa

    function mostrarVistaPrevia(usuarios) {
        tabla.empty();

        if (!usuarios.length) {
            tabla.html(`
                <tr>
                    <td colspan="4" class="text-center">
                        No se generaron registros.
                    </td>
                </tr>
            `);

            totalPreview.text("0 registros");
            return;
        }

        usuarios.forEach(usuario => {
            const estado = usuario.activo
                ? '<span class="badge bg-success">Activo</span>'
                : '<span class="badge bg-secondary">Inactivo</span>';

            const fila = $("<tr>");

            fila.append($("<td>").text(usuario.nombre));
            fila.append($("<td>").text(usuario.email));
            fila.append($("<td>").text(
                new Date(usuario.fechaRegistro).toLocaleDateString("es-MX")
            ));
            fila.append($("<td>").html(estado));

            tabla.append(fila);
        });

        totalPreview.text(`${usuarios.length} registros`);
    }

    function limpiarVistaPrevia() {
        usuariosPreview = [];

        tabla.html(`
            <tr>
                <td colspan="4" class="text-center">
                    Genera una vista previa para consultar los usuarios.
                </td>
            </tr>
        `);

        totalPreview.text("0 registros");
        btnGenerar.prop("disabled", true);
    }

    //#endregion

    //#region API

    async function enviarSolicitud(url, parametros, json = false) {
        try {
            btnVistaPrevia.prop("disabled", true);
            btnGenerar.prop("disabled", true);

            return await $.ajax({
                url: url,
                type: "POST",
                data: json ? JSON.stringify(parametros) : parametros,
                contentType: json
                    ? "application/json; charset=utf-8"
                    : "application/x-www-form-urlencoded; charset=UTF-8",
                headers: {
                    RequestVerificationToken: token
                }
            });
        }
        catch (error) {
            const mensaje = error.responseJSON?.message
                ?? "Ocurrió un error al procesar la solicitud.";

            alert(mensaje);

            return null;
        }
        finally {
            btnVistaPrevia.prop("disabled", false);
            btnGenerar.prop("disabled", usuariosPreview.length === 0);
        }
    }

    //#endregion

    //#region Eventos

    btnVistaPrevia.on("click", async function () {
        if (!formulario[0].reportValidity()) {
            return;
        }

        const respuesta = await enviarSolicitud(
            "/Home/VistaPreviaUsuarios",
            obtenerParametros()
        );

        if (respuesta?.success) {
            usuariosPreview = respuesta.data;

            mostrarVistaPrevia(usuariosPreview);

            btnGenerar.prop("disabled", usuariosPreview.length === 0);
        }
    });

    formulario.on("submit", async function (e) {
        e.preventDefault();

        if (!usuariosPreview.length) {
            alert("Primero debes generar una vista previa de los usuarios.");
            return;
        }

        const confirmar = confirm(
            `¿Deseas insertar los ${usuariosPreview.length} usuarios mostrados en la vista previa?`
        );

        if (!confirmar) {
            return;
        }

        const respuesta = await enviarSolicitud(
            "/Home/GenerarUsuarios",
            usuariosPreview,
            true
        );

        if (respuesta?.success) {
            alert(respuesta.message);

            limpiarVistaPrevia();
        }
    });

    formulario.on("input change", "input, select", function () {
        limpiarVistaPrevia();
    });

    //#endregion

    //#region Inicialización

    limpiarVistaPrevia();

    //#endregion

});
