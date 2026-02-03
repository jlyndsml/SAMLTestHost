Imports System.Web.Hosting
Imports System.Text
Imports System.Web
Imports System.Web.UI.HtmlControls
Imports System.Web.UI.WebControls

Public Class InitiateSAML
    Inherits System.Web.UI.Page

    Protected _azureEndPoint As String = String.Empty
    Public ReadOnly Property AzureEndPoint As String
        Get
            Return _azureEndPoint
        End Get
    End Property

    Protected _azureAuthRequest As String = String.Empty
    Public ReadOnly Property AzureAuthRequest As String
        Get
            Return _azureAuthRequest
        End Get
    End Property

    Protected _azureRelayState As String = String.Empty
    Protected ReadOnly Property AzureRelayState As String
        Get
            Return _azureRelayState
        End Get
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' Get optional parameters from query string
            Dim replyUrl As String = Request.QueryString("ReplyURL")
            Dim connectChoice As String = Request.QueryString("Connect")

            If connectChoice = "1" Then
                replyUrl = "https://import.mlschedules.com/MLSAMLConnect.aspx"
            Else
                replyUrl = "https://import.mlschedules.com/MLSAMLAlternateConnect.aspx"
            End If

            Dim relayState As String = Request.QueryString("RelayState")

            ' Generate and send the SAML AuthnRequest
            SendSAMLRequest(replyUrl, relayState)
        End If
    End Sub

    Private Sub SendSAMLRequest(replyUrl As String, relayState As String)
        ' Azure AD configuration
        Dim azureTenantId As String = "4b4e895d-a423-4ff5-a0f1-ebcc7dc9696b"
        Dim azureEndpoint As String = $"https://login.microsoftonline.com/{azureTenantId}/saml2"
        Dim issuer As String = "MLS-import" ' Your Entity ID configured in Azure AD

        ' Generate unique ID and timestamp
        Dim requestId As String = "_" & Guid.NewGuid().ToString("N")
        Dim issueInstant As String = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")

        ' Build SAML AuthnRequest XML
        Dim samlRequest As String = $"<samlp:AuthnRequest
    xmlns:samlp=""urn:oasis:names:tc:SAML:2.0:protocol""
    xmlns:saml=""urn:oasis:names:tc:SAML:2.0:assertion""
    ID=""{requestId}""
    Version=""2.0""
    IssueInstant=""{issueInstant}""
    Destination=""{azureEndpoint}""
    AssertionConsumerServiceURL=""{replyUrl}""
    ProtocolBinding=""urn:oasis:names:tc:SAML:2.0:bindings:HTTP-POST"">
    <saml:Issuer>{issuer}</saml:Issuer>
    <samlp:NameIDPolicy
        Format=""urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress""
        AllowCreate=""true"" />
</samlp:AuthnRequest>"

        ' Base64 encode the SAML request
        Dim samlBytes As Byte() = Encoding.UTF8.GetBytes(samlRequest)
        Dim base64SamlRequest As String = Convert.ToBase64String(samlBytes)

        ' Set the form action to Azure AD endpoint
        _azureEndPoint = azureEndpoint

        ' Create hidden input for SAMLRequest
        _azureAuthRequest = Server.HtmlEncode(base64SamlRequest)

        ' Add RelayState if provided
        If Not String.IsNullOrEmpty(relayState) Then
            _azureRelayState = Server.HtmlEncode(relayState)
        End If
    End Sub
End Class
