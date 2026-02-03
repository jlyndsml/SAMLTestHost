Public Class MLSAMLAlternateConnect
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not HttpContext.Current.Request.HttpMethod.Equals("POST") Then
            '--not a post, we can only accept posts
            Response.Write("<H1>Not a post</H1>")
        Else
            Dim xmlValue As String = String.Empty

            Try
                MLSysLog.SysLog.LogMessage(ApplicationManager.DbConnectionString,
                                contextId:=HttpContext.Current.Session.SessionID,
                                loginUserEmail:=SessionManager.UserEmail,
                                applicationPath:="MLSAMLAlternateConnect",
                                message:="POST MLSAMLAlternateConnect.aspx",
                                webContext:=HttpContext.Current,
                                elapsedSeconds:=0)

                Dim samlResponse As String = Request.Form("SAMLResponse")
                xmlValue = Base64Decode(samlResponse)

                Dim user As SAMLVerifyLib.Models.SAMLVerifiedUser
                Dim verify As New SAMLVerifyLib.VerifySAML()

                'Response.Write("<div>" & Server.HtmlEncode(xmlValue) & "</div>")

                verify.CertValueOverride = "MIIC8DCCAdigAwIBAgIQOy+7DAyovbVMXRN19y72rDANBgkqhkiG9w0BAQsFADA0MTIwMAYDVQQDEylNaWNyb3NvZnQgQXp1cmUgRmVkZXJhdGVkIFNTTyBDZXJ0aWZpY2F0ZTAeFw0yMzA2MTUwMTIwMzZaFw0yNjA2MTUwMTIwMzVaMDQxMjAwBgNVBAMTKU1pY3Jvc29mdCBBenVyZSBGZWRlcmF0ZWQgU1NPIENlcnRpZmljYXRlMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAsocRUwVLDhCwxpN4JPOtKhfy5yw9wPJpYpk7LTGRgPqFmzgm+fR07XJ9FOn0SIaug5cLD9Uq6/jSAslBj2qqRWSl7RJFo7Sj+zAdQuy26PefY6YiBzvByrqmnsfNnUpqa6VvlCPbfC+79e2iKalTUtcwfgIManwW9awdnRycF4SA2tqGVq5IjrDyODF69RgWJjO3HxKm/zmEctQChoeWtm0dF5LonkezZObQTi96MKBUMf11Yz5L/ijo4ivvn3GFn57Dh1s15dt64ER4zwdgK5Ln3qpGMAp9hjxde3lt/A/ExUVZadgsmoNfx5P4Dr0HbzbhCYQ6J9QMPZNjSRS/jQIDAQABMA0GCSqGSIb3DQEBCwUAA4IBAQAfG5+/oYFJWuYilCe2a0iv/X4ontffS35dTLRA60SgOyvotMbB4LFOyHdvE10aGiPZ767VEHuzIV6VkIedPtTRBbr/oxZJRgl1nZscCfZswv/WwqMrnH9WCGacrnqB8ZMZM7HPTQOayj9EcOlohdsyOt9/wXViqLo38l8InBG2JiZ/LKIYUa+QVUEY15bb6CAeDrNybCKjZDR0ImGErr9wSpjcQmK3OAYkVL/RDXy6NLg0oRAGfs/h5GhJWL0lXyNxHvwWv2dOgSjm0Pq58glwKECs54FY3Y6lJqvHID/5ezp7OqhVT6s2XyUeTlGN5M2NVGsh+Dg9r7jZcjAKubv8"
                Try
                    user = verify.Verify(xmlValue, ApplicationManager.DbConnectionString)
                    If user.IsVerified Then
                        Response.Write("<h1>Login successful</h1>")
                    End If

                Catch ex As Exception
                    MLSysLog.SysLog.LogMessage(ApplicationManager.DbConnectionString,
                                    contextId:=HttpContext.Current.Session.SessionID,
                                    loginUserEmail:=SessionManager.UserEmail,
                                    applicationPath:="MLSAMLAlternateConnect",
                                    message:=$"POST MLSAMLAlternateConnect.aspx verify failed {ex.Message} and {ex.StackTrace}",
                                    webContext:=HttpContext.Current,
                                    elapsedSeconds:=0)
                End Try

                Dim messages As List(Of String) = SAMLVerifyLib.VerifySAML.GetMessages()

                MLSysLog.SysLog.LogMessage(ApplicationManager.DbConnectionString,
                                contextId:=HttpContext.Current.Session.SessionID,
                                loginUserEmail:=SessionManager.UserEmail,
                                applicationPath:="MLSAMLAlternateConnect",
                                message:=$"SAML Verify message count: {messages.Count}",
                                webContext:=HttpContext.Current,
                                elapsedSeconds:=0)

                For Each message As String In messages
                    MLSysLog.SysLog.LogMessage(ApplicationManager.DbConnectionString,
                                contextId:=HttpContext.Current.Session.SessionID,
                                loginUserEmail:=SessionManager.UserEmail,
                                applicationPath:="MLSAMLAlternateConnect",
                                message:=$"SAML Verify: {message}",
                                webContext:=HttpContext.Current,
                                elapsedSeconds:=0)
                Next

            Catch ex As Exception
                Response.Write("<H1>" & ex.Message & "</H1>")
                Response.Write("<H3>" & ex.StackTrace & "</H3>")

                MLSysLog.SysLog.LogMessage(ApplicationManager.DbConnectionString,
                                contextId:=HttpContext.Current.Session.SessionID,
                                loginUserEmail:=SessionManager.UserEmail,
                                applicationPath:="MLSAMLAlternateConnect",
                                message:=$"POST MLSAMLAlternateConnect.aspx failed {ex.Message} and {ex.StackTrace}",
                                webContext:=HttpContext.Current,
                                elapsedSeconds:=0)
            End Try
        End If
    End Sub

    Protected Function Base64Decode(samlResponse As String) As String
        Dim retVal As String = String.Empty

        Dim valueBytes = System.Convert.FromBase64String(samlResponse)
        retVal = Encoding.UTF8.GetString(valueBytes)

        Return retVal
    End Function
End Class