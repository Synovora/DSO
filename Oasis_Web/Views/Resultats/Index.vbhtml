@Imports Oasis_Common
@Code
    ViewBag.Title = "Resultats"
    ViewBag.pTitle = "Resultats de " & ViewBag.Patient.PatientPrenom & " " & ViewBag.Patient.PatientNom & " (" & Format(ViewBag.Patient.PatientDateNaissance, "dd/MM/yyyy") & ")"
    ViewBag.pageTitle = "Synovora"
    Layout = "~/Views/Shared/_Layout.vbhtml"

    Dim sousEpisodeLibelles As List(Of SelectListItem) = ViewData("sousEpisodeLibelles")
    Dim SousEpisodeSousLibelle As List(Of SelectListItem) = ViewData("SousEpisodeSousLibelle")

    Dim pageCourante As Integer = ViewBag.Page
    Dim parPage As Integer = ViewBag.PageCount
    Dim total As Integer = ViewBag.PageTotal
    Dim dernierePage As Integer = Math.Max(0, (total - 1) \ parPage)
    Dim premier As Integer = Math.Min(pageCourante * parPage + 1, total)
    Dim dernier As Integer = Math.Min((pageCourante + 1) * parPage, total)
End Code

@Section styles
    <link href="~/assets/libs/select2/css/select2.min.css" rel="stylesheet" type="text/css" />
    <link href="~/assets/libs/bootstrap-datepicker/css/bootstrap-datepicker.min.css" rel="stylesheet">
    <link href="~/assets/libs/datatables.net-bs4/css/dataTables.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="~/assets/libs/datatables.net-responsive-bs4/css/responsive.bootstrap4.min.css" rel="stylesheet" type="text/css" />
    <link href="~/assets/css/app.css" id="app-style" rel="stylesheet" type="text/css" />
End section

<style>
    .cursor-pointer {
        cursor: pointer;
    }
</style>

@Using Html.BeginForm("index", "Resultats")
    @<div class="grid">
        <div Class="row g-col-2">
            <div Class="w-100">
                <div Class="card mb-0">
                    <div Class="card-body d-flex flex-column gap-2">
                        <div class="card-title bg-soft-primary">
                            <h5>Filtre</h5>
                        </div>
                        <div>
                            <p Class="mb-2">Type:</p>
                            @Html.DropDownList("MySousEpisodeLibelles", sousEpisodeLibelles, New With {.Class = "form-control", .onchange = "submit();", .autopostback = "true"})
                        </div>
                        @if SousEpisodeSousLibelle.Count > 0 Then
                            @<div>
                                <p Class="mb-2">Sous Type:</p>
                                @Html.DropDownList("MySousEpisodeSousLibelle", SousEpisodeSousLibelle, New With {.Class = "form-control", .onchange = "submit();", .autopostback = "true"})
                            </div>
                        End If
                    </div>
                </div>
            </div>
        </div>
        <div Class="row g-col-10">
            <div Class="col-xl-12">
                <div Class="card">
                    <div Class="card-body">
                        <div Class="card-title bg-soft-primary d-flex justify-content-between">
                            <h5>
                                Liste des resultats @premier -> @dernier sur @total resultats
                            </h5>
                            <div class="d-flex p-2 gap-1 align-self-center align-items-center">
                                @If pageCourante > 0 Then
                                    @<button name="Page" value="0" type="submit" title="Première page"><i class="mdi mdi-chevron-double-left"></i></button>
                                    @<button name="Page" value="@(pageCourante - 1)" type="submit" title="Page précédente"><i class="mdi mdi-chevron-left"></i></button>
                                End If
                                <p class="px-2 my-auto">Page @(pageCourante + 1)</p>
                                @If pageCourante < dernierePage Then
                                    @<button name="Page" value="@(pageCourante + 1)" type="submit" title="Page suivante"><i class="mdi mdi-chevron-right"></i></button>
                                    @<button name="Page" value="@dernierePage" type="submit" title="Dernière page"><i class="mdi mdi-chevron-double-right"></i></button>
                                End If
                            </div>
                        </div>

                        <div class="table-responsive">
                            <table class="table mb-0 table-hover">
                                <thead>
                                    <tr>
                                        <th>Type</th>
                                        <th>Sous Type</th>
                                        <th>Date</th>
                                        <th>Pathologie</th>
                                        <th>Conclusion</th>
                                    </tr>
                                </thead>
                                <tbody id="accordionExample">
                                    @For Each item In ViewBag.Resultats
                                        Dim idLigne As String = "accordion" & item.Value
                                        Dim premiereReponse As SousEpisodeReponse = item.Element(0)
                                        @<tr data-toggle="collapse" data-target="#@idLigne" class="clickable cursor-pointer">
                                            <td>@premiereReponse.SousEpisodeLibelle</td>
                                            <td>@premiereReponse.SousEpisodeSousLibelle</td>
                                            <td>@Format(premiereReponse.HorodateCreation, "dd/MM/yyyy")</td>
                                            <td>@premiereReponse.TypeActivite</td>
                                            <td>@premiereReponse.Conclusion</td>
                                        </tr>
                                        @<tr id="@idLigne" class="collapse" data-parent="#accordionExample">
                                            <td colspan="5" class="bg-light">
                                                <table class="table mb-0">
                                                    <thead>
                                                        <tr>
                                                            <th>Type de fichier</th>
                                                            <th>Date</th>
                                                            <th>Actions</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        @For Each resultat As SousEpisodeReponse In item.Element
                                                            @<tr>
                                                                <td>@resultat.Commentaire</td>
                                                                <td>@resultat.HorodateCreation.ToString("'le' dd/MM/yyyy 'a' HH'h'mm")</td>
                                                                <td><a href="@Url.Action("download", "Resultats", New With {.fileName = resultat.NomFichier})" class="btn btn-primary btn-sm w-xs">Voir</a></td>
                                                            </tr>
                                                        Next
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    Next
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
End Using
