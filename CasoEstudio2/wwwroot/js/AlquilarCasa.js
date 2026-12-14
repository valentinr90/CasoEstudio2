$(document).ready(function () {

    function consultarPrecio() {

        var idCasa = $("#IdCasa").val();

        $("#PrecioCasa").val("");

        if (idCasa != null && idCasa != "0") {

            $.ajax({
                url: $("#IdCasa").data("url"),
                type: 'GET',
                data: { idCasa: idCasa },

                success: function (respuesta) {

                    if (respuesta != null &&
                        $("#IdCasa").val() == idCasa) {

                        $("#PrecioCasa").val(respuesta);
                    }
                },

                error: function () {

                    if ($("#IdCasa").val() == idCasa) {
                        $("#PrecioCasa").val("");
                    }
                }
            });
        }
    }

    $("#IdCasa").change(function () {
        consultarPrecio();
    });

    consultarPrecio();
});