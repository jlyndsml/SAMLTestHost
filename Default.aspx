<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Default.aspx.vb" Inherits="SAMLTestHost._Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Welcome to Import.MLSchedules.Com</h1>
            <h3>This site is used for SAML testing</h3>

            <div style="margin-top:25px; border:solid 1px black; padding:5px;">
                <a href="https://import.mlschedules.com/MLSAMLLogin.aspx" id="btnAzure" class="btn btn-lg btn-external-login login-box">
                    <span>
                        <img src="images/icons/azure.png" alt="Log in with Microsoft " style="vertical-align:middle;height: 20px; width: 20px; margin-right: 20px; margin-bottom: 5px"/>
                        <span>Go to login test page</span>
                    </span>
                </a>
            </div>
        </div>
    </form>
</body>
</html>
