<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebForm_CRUD_GV.Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Employee CRUD - GridView</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Employee CRUD System (SQL Server)</h2>

        <!-- Hidden ID -->
        <asp:HiddenField ID="hfId" runat="server" />

        <!-- SEARCH -->
        <div>
            <b>Search By ID:</b>
            <asp:TextBox ID="txtSearchId" runat="server"></asp:TextBox>

            <asp:Button ID="btnSearch" runat="server"
                Text="Search"
                OnClick="btnSearch_Click" />

            <asp:Button ID="btnShowAll" runat="server"
                Text="Show All"
                OnClick="btnShowAll_Click" />
        </div>

        <hr />

        <!-- FORM -->
        <div>
            Name:
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" Display="Dynamic" ErrorMessage="Name is Mandatory" ForeColor="Red"></asp:RequiredFieldValidator>
            <br />
            <br />

            Age:
            <asp:TextBox ID="txtAge" runat="server"></asp:TextBox>
            <br />
            <br />


            <asp:RequiredFieldValidator
                ID="rfvAge"
                runat="server"
                ControlToValidate="txtAge"
                ErrorMessage="Age is required"
                ForeColor="Red"
                Display="Dynamic" />

            <asp:RangeValidator
                ID="rvAge"
                runat="server"
                ControlToValidate="txtAge"
                MinimumValue="18"
                MaximumValue="60"
                Type="Integer"
                ErrorMessage="Age must be between 18 and 60"
                ForeColor="Red"
                Display="Dynamic" />


            Role:
            <asp:TextBox ID="txtRole" runat="server"></asp:TextBox>
            <br />
            <br />

            Joining Date:
            <asp:TextBox ID="txtDate" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <br />

            Phone:
            <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
            <br />
            <br />

            <asp:Button ID="btnInsert" runat="server"
                Text="Insert"
                OnClick="btnInsert_Click" />

            <asp:Button ID="btnUpdate" runat="server"
                Text="Update"
                OnClick="btnUpdate_Click" />

            <asp:Button ID="btnClear" runat="server"
                Text="Clear"
                OnClick="btnClear_Click" />
        </div>

        <hr />

        <h3>Click SELECT to Edit Record</h3>

        <!-- GRIDVIEW -->
        <asp:GridView ID="gvEmployees"
            runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="Id"
            OnSelectedIndexChanged="gvEmployees_SelectedIndexChanged"
            OnRowDeleting="gvEmployees_RowDeleting"
            BorderWidth="1"
            CellPadding="5"
            Width="100%">

            <Columns>
                <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Age" HeaderText="Age" />
                <asp:BoundField DataField="Role" HeaderText="Role" />
                <asp:BoundField DataField="JoiningDate" HeaderText="Joining Date" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField DataField="PhoneNumber" HeaderText="Phone" />


                <asp:CommandField ShowSelectButton="True" ShowDeleteButton="True" />
            </Columns>

        </asp:GridView>

    </form>
</body>
</html>

