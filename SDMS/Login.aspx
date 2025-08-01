<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SDMS.SDMS.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Security Deployment Management System</title>
      <style>
      body {
          margin: 0;
          padding: 0;
          font-family: Arial, sans-serif;

          background: url('../Image/jj.jpeg') no-repeat center center fixed;
          background-size: cover;
          height: 100vh;
      }

      .login-container {
          width: 479px;
          margin: 119px 19px 80px 550px;
          border-radius: 10px;
          box-shadow: 0 0 15px rgba(0,0,0,0.3);
          padding: 40px;
      }

      h2 {
          text-align: center;
          color: #333333;
          margin-bottom: 30px;
          font-size: 24px;
      }

      label {
          font-weight: bold;
          color: #333333;
          margin-bottom: 5px;
          display: block;
      }

      input[type=text],
      input[type=password] {
          width: 100%;
          padding: 12px;
          margin-bottom: 20px;
          border: 1px solid #cccccc;
          border-radius: 5px;
          font-size: 14px;
      }

      .btn {
          border-style: none;
          border-color: inherit;
          border-width: medium;
          padding: 12px;
          background: #007bff;
          color: #ffffff;
          border-radius: 5px;
          font-size: 16px;
          cursor: pointer;
          transition: background 0.3s ease;
          margin-left: 63px;
      }

      .btn:hover {
          background: #0056b3;
      }

      .message {
          margin-top: 20px;
          text-align: center;
          font-weight: bold;
          font-size: 14px;
      }

      .top-logo {
          text-align: center;
          margin-bottom: 30px;
      }

      .top-logo img {
          width: 120px;
          height: auto;
      }
  </style>
</head>
<body>
    <form id="form1" runat="server">
         <div class="login-container" style="font-size: large; font-weight: 200; font-style: italic; height: 393px;">
     <div class="top-logo">
         <img src="../Image/pop.jpeg" 
          <%--src="image/pop.jpeg"--%> alt="Security Logo" style="background-color: #808080" />
     </div>

     <asp:Label ID="lblUsername" runat="server" Text="Username" ForeColor="White"></asp:Label>
     <asp:TextBox ID="txtUsername" runat="server" placeholder="Enter username"></asp:TextBox>

     <asp:Label ID="lblPassword" runat="server" Text="Password" ForeColor="White"></asp:Label>
     <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Enter password"></asp:TextBox>

     <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" Height="58px" Width="259px" />

             <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

     <asp:Label ID="lblMessage" runat="server" CssClass="message" ForeColor="White"></asp:Label>
 </div>
    </form>
</body>
</html>
