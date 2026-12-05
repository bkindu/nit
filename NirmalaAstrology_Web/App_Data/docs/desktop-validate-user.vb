' Sample VB.NET HttpClient call for POST /api/desktop/validate-user
' Docs only — do not paste into calc/UI modules without review.

Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json.Linq

Public Class DesktopValidateSample
    Public Shared Async Function ValidateAsync(baseUrl As String, username As String, password As String, deviceId As String) As Task(Of JObject)
        Using client As New HttpClient()
            client.BaseAddress = New Uri(baseUrl.TrimEnd("/"c) & "/")
            Dim payload = New JObject From {
                {"username", username},
                {"password", password},
                {"deviceId", deviceId}
            }
            ' Alternate licence mode:
            ' payload = New JObject From {{"licenceKey", "YOUR-KEY"}, {"deviceId", deviceId}}

            Dim content As New StringContent(payload.ToString(), Encoding.UTF8, "application/json")
            Dim resp = Await client.PostAsync("api/desktop/validate-user", content)
            Dim json = Await resp.Content.ReadAsStringAsync()
            Dim obj = JObject.Parse(json)
            ' obj("valid"), obj("role"), obj("licenceExpiresAt"), obj("token")
            Return obj
        End Using
    End Function
End Class
