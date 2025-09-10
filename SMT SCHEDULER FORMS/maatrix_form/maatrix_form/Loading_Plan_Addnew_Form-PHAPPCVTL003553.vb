Public Class Loading_Plan_Addnew_Form
    Public sql As New dataclass
    Public index As Integer
    Public selectedrow As DataGridViewRow
    Public locval As String
    Public qtytorun As Integer
    Public remainval As Integer
    Public clickmenu As String

    Public Sub UpdateColors()
        Try
            If dgmain.Rows.Count > 0 Then
                For x As Integer = 0 To dgmain.Rows.Count - 1
                    'On Error Resume Next
                    Try
                        If dgmain.Rows(x).Cells(20).Value Is Nothing Or dgmain.Rows(x).Cells(20).Value <> "RE UPDATE" Then
                            dgmain.Rows(x).DefaultCellStyle.BackColor = Color.White

                        Else
                            dgmain.Rows(x).DefaultCellStyle.BackColor = Color.Pink
                        End If
                    Catch ex As Exception
                        dgmain.Rows(x).DefaultCellStyle.BackColor = Color.White
                    End Try

                Next
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub LoadDataTest()
        'dgmain.Rows.Clear()
        Dim cnt As Integer
        sql.executequery("SELECT * FROM IMPORTED")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrimport As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE BALQTYTORUN > '0' AND ID_IMPORTED LIKE'%" & ctrimport("ID_CODE") & "%'  ORDER BY ID ;")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    For Each ctr As DataRow In sql.dbdt.Rows
                        sql.executequery("SELECT * FROM MODELS WHERE ID='" & ctr("ID_Models") & "' AND PROMODEL='" & locval & "' ;")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            sql.executequery("SELECT * FROM MATRIX WHERE NO_CODE='" & ctr("ID_MATRIX") & "' AND AI_SMT='" & loading_plan_category_form.cataismt & "'")
                            If sql.hasexception(True) Then Exit Sub
                            If sql.recordcount > 0 Then
                                'MsgBox(ctr("ID_IMPORTED"))
                                cnt += 1
                                dgmain.Rows.Add(ctr("ID"), ctr("ID_Models"), ctr("ID_MATRIX"), ctr("Model"), ctr("TLA_DJ"), ctr("TLA_QTY"), ctr("dj_no"), ctr("start_qty"), _
                                                    ctr("BRD_TYPE"), ctr("SubAssy"), ctr("WIPBALANCE"), ctr("QTYTORUN"), ctr("BALQTYTORUN"), ctr("OUTPUT"), _
                                                    ctrimport("REMARKS"), ctr("PROCESS"), ctr("username"), ctr("id_list"), ctr("datereleased"), ctr("ID_IMPORTED"), ctrimport("RE_UPDATE"))

                            End If
                        End If
                    Next
                    UpdateColors()
                Else
                    MsgBox("No Record Found!", vbCritical, Title:="Data")
                End If
            Next
        End If

        If cnt = 0 Then
            MsgBox("No Record To Plan For " & locval.ToUpper, vbCritical, Title:="Add Plan")
        End If
        locval = ""
        cnt = 0
    End Sub

    Private Sub LoadDataLoop()
        Dim cnt As Integer
        sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE BALQTYTORUN > '0' AND STATUS = 'Released' ORDER BY ID ;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM MODELS WHERE ID='" & ctr("ID_Models") & "' AND PROMODEL='" & locval & "' ;")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    sql.executequery("SELECT * FROM MATRIX WHERE NO_CODE='" & ctr("ID_MATRIX") & "' AND AI_SMT='" & loading_plan_category_form.cataismt & "'")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        'MsgBox(ctr("ID_IMPORTED"))
                        sql.executequery("SELECT TOP 1* FROM IMPORTED WHERE ID_CODE = '" & ctr("ID_IMPORTED") & "';")
                        'If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrimport As DataRow In sql.dbdt.Rows
                                cnt += 1
                                'MsgBox(ctr("ID"))
                                dgmain.Rows.Add(ctr("ID"), ctr("ID_Models"), ctr("ID_MATRIX"), ctr("Model"), ctr("TLA_DJ"), ctr("TLA_QTY"), ctr("dj_no"), ctr("start_qty"), _
                                                    ctr("BRD_TYPE"), ctr("SubAssy"), ctr("WIPBALANCE"), ctr("QTYTORUN"), ctr("BALQTYTORUN"), ctr("OUTPUT"), _
                                                    ctrimport("REMARKS"), ctr("PROCESS"), ctrimport("PMC_NAME"), ctr("id_list"), ctr("datereleased"), ctr("ID_IMPORTED"), ctrimport("RE_UPDATE"))

                                sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET MaterialStatus='" & ctrimport("REMARKS") & "' WHERE ID = '" & ctr("ID") & "';")
                                If sql.hasexception(True) Then Exit Sub
                            Next
                        Else
                            'sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID_IMPORTED LIKE '%" &  & "%'")
                            Dim cntval As Integer
                            Dim val As String
                            Dim x As Integer = 0
                            Dim updateval As String
                            Dim updatuser As String
                            cntval = 1
                            Dim splitdata() As String
                            splitdata = ctr("ID_IMPORTED").split("/")
                            For i As Integer = 0 To splitdata.Length - 1
                                sql.executequery("SELECT TOP 1* FROM IMPORTED WHERE ID_CODE = '" & splitdata(i) & "';")
                                If sql.recordcount > 0 Then
                                    For Each ctrimp As DataRow In sql.dbdt.Rows
                                        If i = 0 Then
                                            val = ctrimp("REMARKS")
                                        Else
                                            val = val & "/" & ctrimp("REMARKS")
                                        End If

                                        If ctrimp("RE_UPDATE").ToString.Trim <> "" Then
                                            updateval = ctrimp("RE_UPDATE")
                                        End If

                                        If ctrimp("PMC_NAME").ToString.Trim <> "" Then
                                            updatuser = ctrimp("PMC_NAME")
                                        End If

                                        'If IsDBNull(ctrimp("RE_UPDATE")) = False Then
                                        '    updateval = ctrimp("RE_UPDATE")
                                        'End If
                                    Next
                                End If
                            Next
                            cnt += 1
                            sql.executequery("UPDATE SMT_ASSY_LOAD_RECORD_TEST SET MaterialStatus='" & val & "' WHERE ID = '" & ctr("ID") & "';")
                            If sql.hasexception(True) Then Exit Sub

                            dgmain.Rows.Add(ctr("ID"), ctr("ID_Models"), ctr("ID_MATRIX"), ctr("Model"), ctr("TLA_DJ"), ctr("TLA_QTY"), ctr("dj_no"), ctr("start_qty"), _
                                               ctr("BRD_TYPE"), ctr("SubAssy"), ctr("WIPBALANCE"), ctr("QTYTORUN"), ctr("BALQTYTORUN"), ctr("OUTPUT"), _
                                               val, ctr("PROCESS"), updatuser, ctr("id_list"), ctr("datereleased"), ctr("ID_IMPORTED"), updateval)
                            ''MsgBox(val)
                            updateval = ""
                            ''updatuser = ""
                            val = ""

                        End If
                    End If
                End If
            Next
            'UpdateColors()
        Else

            MsgBox("No Record Found!", vbCritical, Title:="Data")
        End If
        If cnt = 0 Then
            MsgBox("No Record To Plan For " & locval.ToUpper, vbCritical, Title:="Add Plan")
        End If
        locval = ""
        cnt = 0
    End Sub

    Private Sub LoadData()
        'dgmain.Rows.Clear()
        Dim cnt As Integer
        sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE BALQTYTORUN > '0' ORDER BY ID;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM MODELS WHERE ID='" & ctr("ID_Models") & "' AND PROMODEL='" & locval & "' ;")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    sql.executequery("SELECT * FROM MATRIX WHERE NO_CODE='" & ctr("ID_MATRIX") & "' AND AI_SMT='" & loading_plan_category_form.cataismt & "'")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        'MsgBox(ctr("ID_IMPORTED"))
                        sql.executequery("SELECT TOP 1* FROM IMPORTED WHERE ID_CODE = '" & ctr("ID_IMPORTED") & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount > 0 Then
                            For Each ctrimport As DataRow In sql.dbdt.Rows
                                cnt += 1
                                dgmain.Rows.Add(ctr("ID"), ctr("ID_Models"), ctr("ID_MATRIX"), ctr("Model"), ctr("TLA_DJ"), ctr("TLA_QTY"), ctr("dj_no"), ctr("start_qty"), _
                                                    ctr("BRD_TYPE"), ctr("SubAssy"), ctr("WIPBALANCE"), ctr("QTYTORUN"), ctr("BALQTYTORUN"), ctr("OUTPUT"), _
                                                    ctrimport("REMARKS"), ctr("PROCESS"), ctr("username"), ctr("id_list"), ctr("datereleased"), ctr("ID_IMPORTED"), ctrimport("RE_UPDATE"))
                            Next

                        End If
                    End If
                End If
            Next
            UpdateColors()
        Else
            MsgBox("No Record Found!", vbCritical, Title:="Data")
        End If
        If cnt = 0 Then
            MsgBox("No Record To Plan For " & locval.ToUpper, vbCritical, Title:="Add Plan")
        End If
        locval = ""
        cnt = 0
        'loading_plan_category_form.val = ""
        'If login_form.loc = "CAVITE" Then
        '    locval = "ASP"
        'End If
        'sql.executequery("SELECT * FROM SMT_ASSY_LOAD_RECORD_TEST WHERE BALQTYTORUN > '0' ORDER BY ID;")
        'If sql.hasexception(True) Then Exit Sub
        'If sql.recordcount > 0 Then
        '    For Each ctr As DataRow In sql.dbdt.Rows
        '        If login_form.loc = "CAVITE" Then
        '            sql.executequery("SELECT TOP 1* FROM MODELS WHERE ID='" & ctr("ID_Models") & "' AND PROMODEL='ASP' ;")
        '        Else
        '            sql.executequery("SELECT TOP 1* FROM MODELS WHERE ID='" & ctr("ID_Models") & "' AND PROMODEL='CUSTOM';")
        '        End If
        '        If sql.hasexception(True) Then Exit Sub
        '        If sql.recordcount = 0 Then
        '            sql.executequery("SELECT TOP 1* FROM MODELS WHERE ID='" & ctr("ID_Models") & "' AND  PROMODEL='DCDC' ;")
        '            If sql.hasexception(True) Then Exit Sub
        '        End If
        '        For Each q As DataRow In sql.dbdt.Rows
        '            dgmain.Rows.Add(ctr("ID"), ctr("ID_Models"), ctr("ID_MATRIX"), ctr("Model"), ctr("TLA_DJ"), ctr("TLA_QTY"), ctr("dj_no"), ctr("start_qty"), _
        '                            ctr("BRD_TYPE"), ctr("SubAssy"), ctr("WIPBALANCE"), ctr("QTYTORUN"), ctr("BALQTYTORUN"), ctr("OUTPUT"), _
        '                            ctr("remarks"), ctr("PROCESS"), ctr("username"))
        '        Next
        '    Next
        'Else
        '    MsgBox("No Record Found!", vbCritical, Title:="Data")
        'End If
    End Sub

    Private Sub Loading_Plan_Addnew_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgmain.Rows.Clear()
        tsdate.Text = Date.Now.ToShortDateString
        tsusername.Text = login_form.username
        tstime.Text = login_form.logintime
    End Sub

    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick
        Try
            index = e.RowIndex
            selectedrow = dgmain.Rows(index)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub LoadToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoadToolStripMenuItem.Click
        qtytorun = dgmain.Rows(index).Cells(12).Value
        remainval = 0
        Loading_Plan_Select_Machine_Form.ShowDialog()
    End Sub

    Private Sub ASPToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ASPToolStripMenuItem.Click
        clickmenu = 1
        dgmain.Rows.Clear()
        locval = "ASP"
        'LoadData()
        'LoadDataTest()
        LoadDataLoop()
    End Sub

    Private Sub DCDCToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DCDCToolStripMenuItem.Click
        clickmenu = 2
        dgmain.Rows.Clear()
        locval = "CUSTOM"
        'LoadData()
        'LoadDataTest()
        LoadDataLoop()
    End Sub

    Private Sub DCDCToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles DCDCToolStripMenuItem1.Click
        'clickmenu = 3
        dgmain.Rows.Clear()
        locval = "DCDC"
        'LoadData()
        'LoadDataTest()
        LoadDataLoop()
    End Sub
    Private Sub LoadPartialQtyToRunToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoadPartialQtyToRunToolStripMenuItem.Click
        Loading_Plan_PartialQty_Form.ShowDialog()
    End Sub

    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        'LoadData()
        'Timer1.Stop()
    End Sub

    Private Sub dgmain_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles dgmain.CellValidating


    End Sub

    Private Sub DeleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteToolStripMenuItem.Click
        If MsgBox("Do you really want to Delete selected Data?", vbYesNo + vbQuestion, Title:="Delete") = vbYes Then
            For Each ctrdel As DataGridViewRow In dgmain.SelectedRows
                sql.executequery("DELETE FROM SMT_ASSY_LOAD_RECORD_TEST WHERE ID='" & ctrdel.Cells(0).Value & "';")
                If sql.hasexception(True) Then Exit Sub
                dgmain.Rows.Remove(ctrdel)
            Next
            'For Each ctr As DataGridViewRow In dgmain.SelectedRows
            '    dgmain.Rows.Remove(ctr)
            'Next
            MsgBox("Successfully Deleted!", MsgBoxStyle.Information)
        End If
    End Sub
End Class