<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="MLSAMLLogin.aspx.vb" Inherits="SAMLTestHost.MLSAMLLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1">
        <div>
            <a href="InitiateSAML.aspx?Connect=1">Login as Microsoft and redirect to MSSAMLConnect.aspx</a>
        </div>
        <div>
            <a href="InitiateSAML.aspx?Connect=2">Login as Microsoft and redirect to MSSAMLAlternateConnect.aspx</a>
        </div>
    </form>
</body>
</html>
