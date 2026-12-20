$(document).ready(function () {

    function actualizarResumenJornada() {
        var inicio = $("#HoraInicio").val();
        var fin = $("#HoraFin").val();
        var duracion = parseInt($("#DuracionCita").val(), 10) || 30;
        var $resumen = $("#ResumenJornada");
        if (!$resumen.length) return;

        if (!inicio || !fin || fin <= inicio) {
            $resumen.text("");
            return;
        }

        var pIni = inicio.split(":");
        var pFin = fin.split(":");
        var mins = (parseInt(pFin[0], 10) * 60 + parseInt(pFin[1], 10)) - (parseInt(pIni[0], 10) * 60 + parseInt(pIni[1], 10));
        var horas = Math.floor(mins / 60);
        var resto = mins % 60;
        var citasPorDia = Math.floor(mins / duracion);
        var textoHoras = resto > 0 ? (horas + " h " + resto + " min") : (horas + " horas");

        $resumen.text("Jornada laboral: " + textoHoras + " · Espacio aproximado para " + citasPorDia + " citas por día (" + duracion + " min c/u).");
    }

    $(".btn-preset-jornada").click(function () {
        var inicio = $(this).data("inicio");
        var fin = $(this).data("fin");
        var dias = String($(this).data("dias")).split(",");

        $("#HoraInicio").val(inicio);
        $("#HoraFin").val(fin);

        $(".chk-dia-semana").prop("checked", false);
        dias.forEach(function (d) {
            $("#dia_" + d.trim()).prop("checked", true);
        });

        actualizarResumenJornada();
    });

    $("#HoraInicio, #HoraFin, #DuracionCita").on("change input", actualizarResumenJornada);
    actualizarResumenJornada();

    $("#HorarioMedicoForm").submit(function (e) {

        $(".text-danger.js-error").remove();
        $(".form-control,.form-select").removeClass("is-invalid");

        var esValido = true;

        var idDoctor = $("#IdDoctor").val();
        var horaInicio = $("#HoraInicio").val();
        var horaFin = $("#HoraFin").val();

        if (!idDoctor) {
            mostrarError("#IdDoctor", "Debe seleccionar un doctor.");
            esValido = false;
        }

        if ($(".chk-dia-semana").length > 0) {
            if ($(".chk-dia-semana:checked").length === 0) {
                $("#GrupoDiasSemana").append(
                    '<small class="text-danger js-error d-block mt-1 fw-bold" style="font-size: 0.85rem;">Debe seleccionar al menos un día laboral.</small>'
                );
                esValido = false;
            }
        } else {
            var diaSemana = $("#DiaSemana").val();
            if (!diaSemana) {
                mostrarError("#DiaSemana", "Debe seleccionar el día de la semana.");
                esValido = false;
            }
        }

        if (!horaInicio) {
            mostrarError("#HoraInicio", "La hora de inicio es obligatoria.");
            esValido = false;
        }

        if (!horaFin) {
            mostrarError("#HoraFin", "La hora de fin es obligatoria.");
            esValido = false;
        }

        if (horaInicio && horaFin && horaFin <= horaInicio) {
            mostrarError("#HoraFin", "La hora de fin debe ser mayor que la hora de inicio.");
            esValido = false;
        }

        if (!esValido) {
            e.preventDefault();
        }
    });

    function mostrarError(selector, mensaje) {
        $(selector).addClass("is-invalid");
        $(selector)
            .closest(".form-group")
            .append(
                '<small class="text-danger js-error d-block mt-1 fw-bold" style="font-size: 0.85rem;">'
                + mensaje +
                '</small>'
            );
    }

});