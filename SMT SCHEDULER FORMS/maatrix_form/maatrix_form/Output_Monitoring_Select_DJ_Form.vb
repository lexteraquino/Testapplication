Public Class Output_Monitoring_Select_DJ_Form
    Public sql As New dataclass
    Public index As Integer

    Private Sub Output_Monitoring_Select_DJ_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgmain.Rows.Clear()
        cbdjno.Items.Clear()
        cbdjno.Text = ""
        LoadDataDJ()
        Output_Monitoring_Edit_Form.lblloading.Visible = False
        Output_Monitoring_Edit_Form.pbsearch.Cursor = Cursors.Hand
    End Sub

    Private Sub LoadDataDJ()
        Dim dates As Date = Date.Now
        Dim dateconv As String
        Dim dateval As String
        dateval = Format(Date.Now.Year - 1)
        dateconv = Format(Date.Now, "yyyy")

        sql.executequery("SELECT DISTINCT DJ_NO FROM WIP_TEST WHERE YEARMODIFIED='" & dateval & "' OR YEARMODIFIED='" & dateconv & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrwip As DataRow In sql.dbdt.Rows
                cbdjno.Items.Add(ctrwip("DJ_NO"))
            Next
        Else
            MsgBox("No Data to Display!", MsgBoxStyle.Critical, Title:="Search")
        End If
    End Sub

    Private Sub LoadSelectedData()
        Output_Monitoring_Edit_Form.cbdays.Items.Clear()
        Output_Monitoring_Edit_Form.cbmachine.Items.Clear()
        Output_Monitoring_Edit_Form.txtbalance.Text = dgmain.Rows(index).Cells(11).Value
        Output_Monitoring_Edit_Form.txtbrdtype.Text = dgmain.Rows(index).Cells(7).Value
        Output_Monitoring_Edit_Form.txtmodel.Text = dgmain.Rows(index).Cells(6).Value
        Output_Monitoring_Edit_Form.txtoutput.Text = dgmain.Rows(index).Cells(13).Value
        Output_Monitoring_Edit_Form.txtremarks.Text = dgmain.Rows(index).Cells(20).Value
        Output_Monitoring_Edit_Form.txtremarksuph.Text = dgmain.Rows(index).Cells(24).Value
        Output_Monitoring_Edit_Form.txtsubdj.Text = dgmain.Rows(index).Cells(9).Value
        Output_Monitoring_Edit_Form.txtsubqty.Text = dgmain.Rows(index).Cells(10).Value
        Output_Monitoring_Edit_Form.txttladj.Text = dgmain.Rows(index).Cells(8).Value
        Output_Monitoring_Edit_Form.cbmachine.Items.Add(dgmain.Rows(index).Cells(4).Value)
        Output_Monitoring_Edit_Form.cbmachine.SelectedIndex = 0
        Output_Monitoring_Edit_Form.cbdayshift.SelectedItem = dgmain.Rows(index).Cells(25).Value
        Output_Monitoring_Edit_Form.cbendorsed.SelectedItem = dgmain.Rows(index).Cells(26).Value
        'Output_Monitoring_Edit_Form.cbdays.Items.Add()
        Dim datefirst As Date
        Dim datesecond As Date
        Dim dateval1 As String
        Dim dateval2 As String

        datefirst = Date.Now.ToShortDateString
        datesecond = DateAdd(DateInterval.Day, 1, datefirst)
        dateval2 = Format(datesecond, "MM/dd/yyyy")
        dateval1 = Format(datefirst, "MM/dd/yyyy")
        Output_Monitoring_Edit_Form.cbdays.Items.Add(dateval1)
        Output_Monitoring_Edit_Form.cbdays.Items.Add(dateval2)
        If Output_Monitoring_Edit_Form.cbdays.Items.Contains(dgmain.Rows(index).Cells(27).Value) Then
            Output_Monitoring_Edit_Form.cbdays.SelectedItem = dgmain.Rows(index).Cells(27).Value
        Else
            Output_Monitoring_Edit_Form.cbdays.Items.Add(dgmain.Rows(index).Cells(27).Value)
            Output_Monitoring_Edit_Form.cbdays.SelectedItem = dgmain.Rows(index).Cells(27).Value
        End If
    End Sub
    Private Sub LoadDataDG()
        dgmain.Rows.Clear()
        sql.executequery("SELECT * FROM WIP_TEST WHERE DJ_NO='" & cbdjno.Text & "' ORDER BY planrundate;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrwip As DataRow In sql.dbdt.Rows
                dgmain.Rows.Add(ctrwip("ID_WIP"), ctrwip("ID_ASSY_LOAD_RECORD"), ctrwip("ID_MATRIX"), ctrwip("ID_LOADING_PLAN"), ctrwip("line"), ctrwip("planrundate"), ctrwip("MODEL"), ctrwip("BRD_TYPE"), _
                                ctrwip("TLA_DJ"), ctrwip("DJ_NO"), ctrwip("START_QTY"), ctrwip("WIPBALANCE"), ctrwip("QTR"), ctrwip("OUTPUT"), ctrwip("ACTUAL_UPH"), ctrwip("planrundatefrom"), ctrwip("planrundateto"), _
                                ctrwip("PLANPMCREMARKS"), ctrwip("PROCESS"), ctrwip("MPROCAT"), ctrwip("REMARKS"), ctrwip("SUBASSY"), ctrwip("BRD_PER_PANEL"), ctrwip("actualmountedparts"), ctrwip("REMARKSUPH"), _
                                ctrwip("DAYSHIFT"), ctrwip("ENDORSEDTO"), ctrwip("DAYS"))
            Next
        Else
            MsgBox("No Data to Display!", MsgBoxStyle.Critical, Title:="Search")
        End If
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        Me.Close()
        
    End Sub

    Private Sub cbdjno_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles cbdjno.SelectedIndexChanged
        LoadDataDG()
    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        index = e.RowIndex
    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellContentClick

    End Sub

    Private Sub btnselect_Click(sender As Object, e As EventArgs) Handles btnselect.Click
        Me.Close()
        LoadSelectedData()
    End Sub

    Private Sub ToolStrip2_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip2.ItemClicked

    End Sub
End Class