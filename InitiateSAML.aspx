<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="InitiateSAML.aspx.vb" Inherits="SAMLTestHost.InitiateSAML" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Initiating SAML Authentication</title>
</head>
<body onload="document.forms[0].submit()">
    <form id="form1" method="post" action="<%=AzureEndPoint %>">
        <div>
            <p>Redirecting to Azure AD for authentication...</p>
            
            <input type="hidden" name="SAMLRequest" value="<%=AzureAuthRequest %>" />
            <input type="hidden" name="RelayState" value="<%=AzureRelayState%>" />

            <input type="submit" value="submit" />

            <noscript>
                <p>JavaScript is disabled. Click the button below to continue.</p>
                <input type="submit" value="Continue to Azure AD" />
            </noscript>
        </div>
    </form>
</body>
</html>
