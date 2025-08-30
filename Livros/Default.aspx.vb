Imports System.Data.SqlClient

Public Class _Default
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        List()
    End Sub

    Protected Sub btnGravar_Click(sender As Object, e As EventArgs) Handles btnGravar.Click
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString)


        Dim nome As String = txtNome.Text
        Dim descricao As String = txtDescricao.Text

        Dim id As Integer
        If Not Integer.TryParse(txtId.Text, id) Then
            MsgBox("ID inválido!")
            Exit Sub
        End If

        Dim preco As Decimal
        If Not Decimal.TryParse(txtPreco.Text, preco) Then
            MsgBox("Preço inválido!")
            Exit Sub
        End If

        Dim quantidade As Integer
        If Not Integer.TryParse(txtQuantidade.Text, quantidade) Then
            MsgBox("Quantidade inválida!")
            Exit Sub
        End If



        Connect.Open()
        Dim sql As String = "INSERT INTO Item (Id, Nome, Descricao, Preco, Quantidade) " & " VALUES (@id, @nome, @descricao, @preco, @quantidade)"
        Dim command As New SqlCommand(sql, Connect)
        command.Parameters.AddWithValue("@id", id)
        command.Parameters.AddWithValue("@nome", nome)
        command.Parameters.AddWithValue("@descricao", descricao)
        command.Parameters.AddWithValue("@preco", preco)
        command.Parameters.AddWithValue("@quantidade", quantidade)
        command.ExecuteNonQuery()
        Connect.Close()
        MsgBox("Gravado com sucesso!")
        List()

    End Sub
    ' listar elementos no datagrid
    Protected Sub List()
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString)
        ' se conecta com sqlconnection
        Dim command As New SqlCommand("select * from Item", Connect) 'executa o comando com os dois parametros ai
        Dim sd As New SqlDataAdapter(command) 'pega os resultados da consulta
        Dim dt As New DataTable 'cria tabela
        sd.Fill(dt) 'insere os dados da consulta na tabela
        GridView1.DataSource = dt 'define a origem de dados do gridview
        GridView1.DataBind()    'exibe os resultados

    End Sub

    Protected Sub btnAtualizar_Click(sender As Object, e As EventArgs) Handles btnAtualizar.Click
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString)

        Dim nome As String = txtNome.Text
        Dim descricao As String = txtDescricao.Text

        Dim id As Integer
        If Not Integer.TryParse(txtId.Text, id) Then
            MsgBox("ID inválido!")
            Exit Sub
        End If

        Dim preco As Decimal
        If Not Decimal.TryParse(txtPreco.Text, preco) Then
            MsgBox("Preço inválido!")
            Exit Sub
        End If

        Dim quantidade As Integer
        If Not Integer.TryParse(txtQuantidade.Text, quantidade) Then
            MsgBox("Quantidade inválida!")
            Exit Sub
        End If

        Connect.Open()
        Dim sql As String = "UPDATE Item SET " & "Nome = @nome, " & "Descricao = @descricao, " & "Preco = @preco, " & "Quantidade = @quantidade WHERE Id = @id"
        Dim command As New SqlCommand(sql, Connect)

        command.Parameters.AddWithValue("@id", id)
        command.Parameters.AddWithValue("@nome", nome)
        command.Parameters.AddWithValue("@descricao", descricao)
        command.Parameters.AddWithValue("@preco", preco)
        command.Parameters.AddWithValue("@quantidade", quantidade)
        command.ExecuteNonQuery()

        Connect.Close()
        MsgBox("Atualizado com sucesso!")
        List()


    End Sub

    Protected Sub btnDeletar_Click(sender As Object, e As EventArgs) Handles btnDeletar.Click
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString)



        Dim id As Integer
        If Not Integer.TryParse(txtId.Text, id) Then
            MsgBox("ID inválido!")
            Exit Sub
        End If



        Connect.Open()
        Dim sql As String = "DELETE FROM Item WHERE Id = @id"
        Dim command As New SqlCommand(sql, Connect)
        command.Parameters.AddWithValue("@id", id)
        command.ExecuteNonQuery()

        Connect.Close()
        MsgBox("Deletado com sucesso!")

        Connect.Close()
        List()



    End Sub

    Protected Sub btnProcurar_Click(sender As Object, e As EventArgs) Handles btnProcurar.Click
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString)
        Dim id As Integer
        If Not Integer.TryParse(txtId.Text, id) Then
            MsgBox("ID inválido!")
            Exit Sub
        End If
        Connect.Open()
        Dim sql As String = "SELECT * FROM Item WHERE Id = @id"
        Dim command As New SqlCommand(sql, Connect)
        command.Parameters.AddWithValue("@id", id)
        Dim sd As New SqlDataAdapter(command)
        Dim dt As New DataTable

        sd.Fill(dt) 'insere os dados da consulta na tabela
        GridView1.DataSource = dt 'define a origem de dados do gridview
        GridView1.DataBind()    'exibe os resultados
        Connect.Close()


    End Sub
End Class