Public Class Loading_Plan_Add_Machine_Alloc_Form
    Public sql As New dataclass
    Public locval As String

    Public index As Integer

    Dim table As New DataTable
    Dim bs As New BindingSource

    Public Sub LoadTable()
        table.Columns.Add("ID_MATRIX") '0
        table.Columns.Add("MODEL") '1
        table.Columns.Add("BRD_TYPE") '2
        table.Columns.Add("MACHINE") '3
        table.Columns.Add("LINE") '4
        table.Columns.Add("NOC") '5
        table.Columns.Add("UPH") '6
        table.Columns.Add("AI_SMT") '7
        table.Columns.Add("ACTIVE/INACTIVE") '8
        table.Columns.Add("REMARKS") '9
        table.Columns.Add("ID_MACHINE") '10


        bs.DataSource = table
        dgmain.DataSource = table

        dgmain.Columns(0).Visible = False
        dgmain.Columns(1).Width = 150
        dgmain.Columns(2).Width = 150
        dgmain.Columns(5).Width = 75
        dgmain.Columns(6).Width = 75


    End Sub



    Private Sub LoadDataModel()
        cbmodel.Items.Clear()
        cbmodel.Items.Add("All Models")
        cbmodel.SelectedIndex = 0
        sql.executequery("SELECT Distinct MODEL FROM MODELS WHERE PROMODEL='" & locval & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrmodel As DataRow In sql.dbdt.Rows
                cbmodel.Items.Add(ctrmodel("MODEL").ToString)
            Next
        End If
    End Sub

    Private Sub LoadDataMachine()
        sql.executequery("SELECT * FROM MATRIX WHERE MODEL='" & cbmodel.Text & "' AND BRD_TYPE='" & cbbrdtype.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrmatrix As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM MACHINE_ALLOCATION WHERE ID_CODE='" & ctrmatrix("NO_CODE") & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctrmachine As DataRow In sql.dbdt.Rows
                        sql.executequery("SELECT * FROM LINE_TYPE WHERE ID_LINE = '" & ctrmachine("ID_LINE") & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrline As DataRow In sql.dbdt.Rows
                                table.Rows.Add(ctrmachine("ID_CODE"), ctrmachine("MODEL"), ctrmatrix("BRD_TYPE"), ctrline("MACHINE"), ctrline("LINE"), ctrmatrix("NOC"), ctrmachine("UPH_THEORITICAL") _
                                                , ctrmatrix("AI_SMT"), ctrmachine("Active_Inactive"), ctrmachine("REMARKS"), ctrmachine("ID"))
                            Next
                        End If
                    Next
                End If
            Next
        End If
    End Sub

    Private Sub LoadDataBrdType()
        sql.executequery("SELECT Distinct BRD_TYPE FROM MATRIX WHERE MODEL = '" & cbmodel.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrbrdtype As DataRow In sql.dbdt.Rows
                cbbrdtype.Items.Add(ctrbrdtype("BRD_TYPE").ToString)
            Next
        Else
            MsgBox("No Board Type Found On Model : " & cbmodel.Text, vbCritical, Title:="Board Type")
            cbbrdtype.Items.Add("All Boad Type")
            cbbrdtype.SelectedIndex = 0
        End If
    End Sub

    Private Sub clears()
        table.Rows.Clear()
        cbbrdtype.Items.Clear()
        cbmodel.Items.Clear()
        txtsearch.Text = ""
        cbbrdtype.SelectedIndex = -1
        cbmodel.SelectedIndex = -1
        cbmodel.Text = ""
    End Sub

    Private Sub Loading_Plan_Add_Machine_Alloc_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CheckForIllegalCrossThreadCalls = False
        ChangeRecordToolStripMenuItem.Enabled = False
        DeleteRecordToolStripMenuItem.Enabled = False
        table.Columns.Clear()
        clears()
        LoadTable()
        dgmain.Sort(dgmain.Columns(4), System.ComponentModel.ListSortDirection.Ascending)
    End Sub
    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub ASPToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ASPToolStripMenuItem.Click
        locval = "ASP"
        DeleteRecordToolStripMenuItem.Enabled = False
        ChangeRecordToolStripMenuItem.Enabled = False
        LoadDataModel()
    End Sub

    Private Sub DCDCToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DCDCToolStripMenuItem.Click
        locval = "DCDC"
        DeleteRecordToolStripMenuItem.Enabled = False
        ChangeRecordToolStripMenuItem.Enabled = False
        LoadDataModel()
    End Sub

    Private Sub CUSTOMToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CUSTOMToolStripMenuItem.Click
        locval = "CUSTOM"
        DeleteRecordToolStripMenuItem.Enabled = False
        ChangeRecordToolStripMenuItem.Enabled = False
        LoadDataModel()
    End Sub

    Private Sub cbmodel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbmodel.SelectedIndexChanged
        'LoadDataBrdType()
        'dgmain.Rows.Clear()
        table.Rows.Clear()
        cbbrdtype.Items.Clear()
        cbbrdtype.Items.Add("All Boad Type")
        cbbrdtype.SelectedIndex = 0
        DeleteRecordToolStripMenuItem.Enabled = False
        ChangeRecordToolStripMenuItem.Enabled = False
        If cbmodel.SelectedIndex = 0 Or cbmodel.Text = "" Then
        Else

            LoadDataBrdType()
        End If
    End Sub

    Private Sub cbbrdtype_Click(sender As Object, e As EventArgs) Handles cbbrdtype.Click
        
    End Sub

    Private Sub cbbrdtype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbbrdtype.SelectedIndexChanged
        table.Rows.Clear()
        DeleteRecordToolStripMenuItem.Enabled = False
        ChangeRecordToolStripMenuItem.Enabled = False
        LoadDataMachine()

    End Sub

    Private Sub AddNewRecordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddNewRecordToolStripMenuItem.Click
        Loading_Plan_AddNew_MachineRecord_Form.ShowDialog()
    End Sub

    Private Sub ChangeRecordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangeRecordToolStripMenuItem.Click
        Loading_Plan_Edit_Line_Form.ShowDialog()
    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        index = e.RowIndex
        ChangeRecordToolStripMenuItem.Enabled = True
        DeleteRecordToolStripMenuItem.Enabled = True
    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick
        index = e.RowIndex
        ChangeRecordToolStripMenuItem.Enabled = True
        DeleteRecordToolStripMenuItem.Enabled = True
    End Sub

    Private Sub RefreshToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RefreshToolStripMenuItem.Click
        If dgmain.Rows.Count > 0 Then
            table.Rows.Clear()
            DeleteRecordToolStripMenuItem.Enabled = False
            ChangeRecordToolStripMenuItem.Enabled = False
            LoadDataMachine()
        End If
    End Sub

    Private Sub DeleteRecordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteRecordToolStripMenuItem.Click
        If MsgBox("Do You Really Want to Delete The Selected Record?", vbYesNo + vbQuestion, Title:="Delete") = vbYes Then
            sql.executequery("DELETE FROM MACHINE_ALLOCATION WHERE ID='" & dgmain.Rows(index).Cells(10).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            RefreshToolStripMenuItem.PerformClick()
            MsgBox("Selected Data Successfully Deleted!", MsgBoxStyle.Information, Title:="Delete")
        End If
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged

    End Sub
End Class