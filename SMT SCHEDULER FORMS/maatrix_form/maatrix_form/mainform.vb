Public Class mainform
    Public sql As New dataclass
    Public Sub datagrid()
        sql.executequery("SELECT MODEL,BRD_TYPE,USAGE_ASSY_NO,ORACLE_ASSY,DESCRIPTION,PASTE_GLUE,NOC1,PROCESS,SEQUENCE,LCM FROM MATRIX;")
        'error if has
        If sql.hasexception(True) Then Exit Sub
        'captured data
        dgmatrix.DataSource = sql.dbdt
    End Sub
    'search through textbox
    'Private Sub textsearch()
    '    sql.addparam("@MODEL", "%" & txtsearch.Text & "%")
    '    sql.executequery("SELECT MODEL,BRD_TYPE,USAGE_ASSY_NO,ORACLE_ASSY,DESCRIPTION,PASTE_GLUE,NOC1,PROCESS,SEQUENCE,LCM FROM MATRIX WHERE MODEL LIKE @MODEL;")
    '    dgmatrix.DataSource = sql.dbdt
    'End Sub

    'combo box input data
    Private Sub cbxcall()
        cbxsearch.Items.Clear()
        'run query
        sql.executequery("SELECT BRD_TYPE FROM BOARD_ASSY_TYPE ORDER by BRD_TYPE ASC;")
        If sql.hasexception(True) Then Exit Sub
        'loop
        For Each ctr As DataRow In sql.dbdt.Rows
            cbxsearch.Items.Add(ctr("BRD_TYPE").ToString())
        Next
    End Sub
    Private Sub mainform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MdiParent = Form1
        datagrid()
        cbxcall()
    End Sub
    Private Sub cbxsearch_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxsearch.SelectedIndexChanged

    End Sub
End Class