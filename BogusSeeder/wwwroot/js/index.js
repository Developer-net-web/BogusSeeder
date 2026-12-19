
"use strict";

//#region BOGUS SEEDER - DASHBOARD

//#region Selectors

const totalRegistros = $("#totalRegistros");
const ultimaEjecucion = $("#ultimaEjecucion");

//#endregion

//#region API Endpoints

const endpoints = {
    estadisticas: "/Home/ObtenerEstadisticas"
};

//#endregion

//#region Obtener Datos

const cargarEstadisticas = async () => {
    try {
        const respuesta = await $.get(endpoints.estadisticas);

        if (!respuesta.success) return;

        const datos = respuesta.data;

        totalRegistros.text(
            datos.totalRegistros.toLocaleString("es-MX")
        );

        if (datos.ultimaEjecucion) {
            const fecha = new Date(datos.ultimaEjecucion.fechaEjecucion);

            ultimaEjecucion.text(
                fecha.toLocaleString("es-MX", {
                    day: "2-digit",
                    month: "short",
                    year: "numeric",
                    hour: "2-digit",
                    minute: "2-digit"
                })
            );
        } else {
            ultimaEjecucion.text("Sin actividad");
        }

    } catch (error) {
        console.error("Error al cargar las estadísticas:", error);

        totalRegistros.text("—");
        ultimaEjecucion.text("No disponible");
    }
};

//#endregion

//#region Inicialización

$(document).ready(() => {
    cargarEstadisticas();
});

//#endregion

//#endregion
