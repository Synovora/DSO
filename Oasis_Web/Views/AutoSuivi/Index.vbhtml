@Imports Oasis_Common
@Code
    ViewBag.Title = "Auto-Suivi"
    ViewBag.pTitle = "Auto-Suivi"
    ViewBag.pageTitle = "Synovora"
    Layout = "~/Views/Shared/_Layout.vbhtml"
End Code


@Section Styles
    <!-- Sweet Alert-->
    <link href="~/assets/libs/sweetalert2/sweetalert2.min.css" rel="stylesheet" type="text/css" />
End Section

<div class="row">
    <div class="col-xl-4">
        <div class="card">
            <div class="card-body">
                <button Class="btn btn-primary btn-block waves-effect waves-light" id="btnParametreAutoSuiviAdd" disabled>Ajouter des parametres d'auto-suivi</button>
            </div>
        </div>
    </div>
    <div class="col-xl-8">
        <div Class="card" id="autoSuiviCard">
            <div Class="card-body">
                <h4 Class="card-title mb-4 float-sm-left">Parametre(s) d'Auto-Suivi</h4>
                <div Class="clearfix"></div>
                <div>
                    @Using (Html.BeginForm(Nothing, Nothing, FormMethod.Post, New With {.id = "__AjaxAntiForgeryForm"}))
                        @Html.AntiForgeryToken()
                    End Using
                    <form id="myDiv" Class="form-horizontal" data-url="@Url.Action("AutoSuiviValidate", "AutoSuivi" )" autocomplete="off">
                        <div class="d-flex flex-column flex-wrap justify-flex-start">
                            @For i As Integer = 0 To ViewBag.ParametresAutoSuivi.Count - 1
                                @<div class="boxAutoSuiviItem d-flex flex-row justify-content-between lh-condensed mb-2">
                                    <h6 class="my-0">@(If(ViewBag.ParametresAutoSuivi(i).DescriptionPatient = "", ViewBag.ParametresAutoSuivi(i).Description, ViewBag.ParametresAutoSuivi(i).DescriptionPatient))</h6>
                                    <div Class="d-flex flex-row">
                                        <div Class="">
                                            <div class="input-group">
                                                <input type="text" class="form-control" maxlength="11" id="@("ParametreAutoSuivi-" & ViewBag.ParametresAutoSuivi(i).Id)" name="@ViewBag.ParametresAutoSuivi(i).Id" placeholder="">
                                                @If (ViewBag.ParametresAutoSuivi(i).Description <> "PAS") Then
                                                    @<div class="input-group-append">
                                                        <span class="input-group-text" style="width: 80px" id="validationTooltipUsernamePrepend">@ViewBag.ParametresAutoSuivi(i).Unite</span>
                                                    </div>
                                                End If
                                            </div>
                                        </div>
                                        @If (ViewBag.ParametresAutoSuivi(i).Description = "PAS") Then
                                            @<div Class="d-flex flex-row">
                                                <div Class="" style="padding: 10px;">
                                                    <span> / </span>
                                                </div>
                                                <div Class="">
                                                    <div class="input-group">
                                                        <input type="text" class="form-control" maxlength="11" id="@("ParametreAutoSuivi-7")" name="7" placeholder="">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text" style="width: 80px" id="validationTooltipUsernamePrepend">@ViewBag.ParametresAutoSuivi(i).Unite</span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        End If
                                    </div>
                                </div>
                            Next
                        </div>
                        <div class="clearfix"></div>
                        <div Class="mt-3">
                            <button Class="btn btn-primary btn-block waves-effect waves-light" id="btnParametreAutoSuiviValidate">Valider</button>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
</div>

@Section Scripts
    <!-- Sweet Alerts js -->
    <script src="~/assets/libs/sweetalert2/sweetalert2.min.js"></script>

    <!-- Sweet alert init js-->
    <script src="~/assets/js/pages/sweet-alerts.init.js"></script>

    <script src="~/assets/js/app.js"></script>
End section

<script type="text/javascript">
    @* Session("autosuivi") côté serveur : la comparaison portait sur "AutoSuivi",
       une autre clé, et comparait une chaîne à un booléen. La condition n'était
       donc jamais vraie et l'écran ne se mettait jamais à jour après un envoi. *@
    var att = '@Session("autosuivi")'
    if (att === 'True') {
        $("#autoSuiviCard").hide();
        $("#btnParametreAutoSuiviAdd").removeAttr("disabled");
    }
    $("#btnParametreAutoSuiviValidate").click(function (e) {
        e.preventDefault();
        var form = $('#__AjaxAntiForgeryForm');
        var token = $('input[name="__RequestVerificationToken"]', form).val();
        var that = this;
        Swal.fire({
            title: "Etes-vous sure?",
            text: "Vous ne pourrez pas annuler cette action!",
            //type: "info",
            showCancelButton: !0,
            confirmButtonColor: "#34c38f",
            cancelButtonColor: "#f46a6a",
            cancelButtonText: "Non",
            confirmButtonText: "Oui, envoyer les parametres!",
        }).then(function (t) {
            if (t.value) {
                console.log('send', $("#myDiv").serialize(), token, $("myDiv").data('url'))
                $.ajax({
                    url: $("#myDiv").data('url'),
                    type: 'POST',
                    data: {
                        __RequestVerificationToken: token,
                        data: $("#myDiv").serialize()
                    },
                    success: function (result) {
                        Swal.fire("Envoye", "Vos parametres d'auto-suivi ont ete envoyes.", "success");
                        $("#autoSuiviCard").hide();
                        $("#btnParametreAutoSuiviAdd").removeAttr("disabled");
                    },
                    error: function () {
                        Swal.fire("Erreur", "Vos parametres n'ont pas pu etre envoyes. Verifiez les valeurs saisies, puis reessayez.", "error");
                    }
                })
            }
        });
    })
    $("#btnParametreAutoSuiviAdd").click(function (e) {
        e.preventDefault();
        $("#autoSuiviCard").show();
        $("#btnParametreAutoSuiviAdd").attr("disabled", true);
    })
</script>
