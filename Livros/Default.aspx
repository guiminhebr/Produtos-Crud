<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="Livros._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div style=" font-size:xx-large; color: white; background-color: purple"  align="center">
       InfoTop

    </div>




    <div align="center" style="height: 214px">

       

        <table style="width: 74%; margin-left: 77px;">
            <tr>
                <td style="width: 701px">Id</td>
                <td>
                    <asp:TextBox ID="txtId" runat="server"></asp:TextBox>
                    <asp:Button ID="btnProcurar" runat="server" Text="Procurar" />
                </td>
            </tr>
            <tr>
                <td style="width: 701px">Nome</td>
                <td>
                    <asp:TextBox ID="txtNome" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td style="width: 701px">Descrição</td>
                <td>
                    <asp:TextBox ID="txtDescricao" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td style="width: 701px">Preço</td>
                <td>
                    <asp:TextBox ID="txtPreco" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td style="width: 701px">Quantidade</td>
                <td>
                    <asp:TextBox ID="txtQuantidade" runat="server"></asp:TextBox>
                </td>
            </tr>
        </table>

       

        <asp:Button ID="btnGravar" runat="server" Text="Gravar" />
        <asp:Button ID="btnAtualizar" runat="server" Text="Atualizar" />
        <asp:Button ID="btnDeletar" runat="server" Text="Deletar" />

       

    </div>

    <div align="center">


        <asp:GridView ID="GridView1" runat="server" Height="179px" Width="80%">
        </asp:GridView>


    </div>

   

</asp:Content>
