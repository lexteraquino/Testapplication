Imports System.Runtime.InteropServices
Public Class User_Form

    Public sql As New dataclass

    Private Sub User_Form_Load(sender As Object, e As EventArgs)
    End Sub

    Private Sub pbmenu_Click(sender As Object, e As EventArgs) Handles pbmenu.Click
        If lblmenu.Text = "MENU" Then
            Panel3.Width = 152
            lblmenu.Text = "BACK"
            TabControl1.Visible = True
            TabControl1.SelectTab(2)
            padduser.BackColor = Color.FromArgb(4, 63, 115)
            pedituser.BackColor = Color.FromArgb(4, 63, 115)

            sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND admin='ACCESS'")
            If sql.recordcount > 0 Then
                padduser.Visible = True
                pedituser.Visible = True
                gbresponsibility.Visible = True
            Else
                pedituser.Visible = True
                padduser.Visible = True
                gbresponsibility.Visible = False
            End If

        ElseIf lblmenu.Text = "BACK" Then
            Panel3.Width = 1
            lblmenu.Text = "MENU"
            TabControl1.Visible = False
        End If
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        padduser.BackColor = Color.FromArgb(53, 184, 150)
        pedituser.BackColor = Color.FromArgb(4, 63, 115)
        TabControl1.SelectTab(0)
        ClearsEditUser()


    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        pedituser.BackColor = Color.FromArgb(53, 184, 150)
        padduser.BackColor = Color.FromArgb(4, 63, 115)
        TabControl1.SelectTab(1)
        clears()
    End Sub

    Private Sub padduser_Paint(sender As Object, e As PaintEventArgs) Handles padduser.Paint

    End Sub

    Private Sub txtpassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtpassword.KeyPress

        If Not Char.IsLetter(e.KeyChar) Then

            e.Handled = True

            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            Else
                MsgBox("Numbers and Special Character are not allowed!", MsgBoxStyle.Critical, Title:="Password")
            End If
        End If
    End Sub



    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub

    Private Sub pbhide_Click(sender As Object, e As EventArgs) Handles pbhide.Click
        txtpassword.PasswordChar = "*"
        pbshow.Visible = True
        pbhide.Visible = False
    End Sub

    Private Sub pbshow_Click(sender As Object, e As EventArgs) Handles pbshow.Click
        txtpassword.PasswordChar = ""
        pbhide.Visible = True
        pbshow.Visible = False

    End Sub


    Private Sub txtusername_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtusername.KeyPress
        'If Asc(e.KeyChar) < 65 Or Asc(e.KeyChar) > 90 Or Asc(e.KeyChar) < 97 Or Asc(e.KeyChar) > 122 Then
        '    e.Handled = True
        '    If Asc(e.KeyChar) = 8 Then
        '        e.Handled = False
        '    End If
        'End If
        'If Asc(e.KeyChar) < 97 Or Asc(e.KeyChar) > 122 Then
        '    e.Handled = True
        'End If

        If Not Char.IsLetter(e.KeyChar) Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If

    End Sub

    Private Sub txtusername_LostFocus(sender As Object, e As EventArgs) Handles txtusername.LostFocus
        txtusername.Text = txtusername.Text.ToUpper
    End Sub

    Private Sub txtusername_TextChanged(sender As Object, e As EventArgs) Handles txtusername.TextChanged

    End Sub

    Private Sub rbplannerppc_CheckedChanged(sender As Object, e As EventArgs) Handles rbplannerppc.CheckedChanged
        If rbplannerppc.Checked = True Then
            cbxloadplanplanner.Checked = True
            cbxmonitoringppc.Checked = True
            cbxmatrix.Checked = True
            cbxoutputmonitoringview.Checked = True
            cbxoutputmonitoringview.Enabled = True

            cbxloadplanplanner.Enabled = True
            cbxmonitoringppc.Enabled = True


            cbxloadingplanprod.Checked = False
            cbxmonitoringpmc.Checked = False
            cbxoutputmonitoredit.Checked = False
            cbxmatrixview.Checked = False
            cbxoutputmonitoringdelete.Checked = False

            cbxoutputmonitoringdelete.Enabled = False
            cbxmatrixview.Enabled = False
            cbxloadingplanprod.Enabled = False
            cbxoutputmonitoredit.Enabled = False

        End If
    End Sub

    Private Sub rbplannerpmc_CheckedChanged(sender As Object, e As EventArgs) Handles rbplannerpmc.CheckedChanged
        If rbplannerpmc.Checked = True Then
            cbxmonitoringpmc.Checked = True
            cbxmonitoringpmc.Enabled = True
            cbxloadplanplanner.Enabled = True



            cbxloadingplanprod.Checked = False
            cbxloadplanplanner.Checked = False
            cbxmatrix.Checked = False
            cbxmonitoringppc.Checked = False
            cbxoutputmonitoredit.Checked = False
            cbxoutputmonitoringview.Checked = False
            cbxmatrixview.Checked = False
            cbxoutputmonitoringdelete.Checked = False

            cbxoutputmonitoringdelete.Enabled = False
            cbxmatrixview.Enabled = False
            cbxoutputmonitoredit.Enabled = False
            cbxloadingplanprod.Enabled = False
        End If
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        clears()
        ClearsUpdate()
        padduser.Visible = False
        pedituser.Visible = False
        Me.Close()
        main_form.Show()
    End Sub

    Private Sub rbproduction_CheckedChanged(sender As Object, e As EventArgs) Handles rbproduction.CheckedChanged
        If rbproduction.Checked = True Then
            cbxloadingplanprod.Checked = True
            cbxoutputmonitoringview.Checked = True
            cbxoutputmonitoredit.Checked = True
            cbxmatrixview.Checked = True
            cbxoutputmonitoredit.Enabled = True
            cbxloadingplanprod.Enabled = True
            cbxoutputmonitoringview.Enabled = True
            cbxmatrixview.Enabled = True


            cbxloadplanplanner.Checked = False
            cbxmatrix.Checked = False
            cbxmonitoringpmc.Checked = False
            cbxmonitoringpmc.Enabled = False
            cbxmonitoringppc.Checked = False
            cbxoutputmonitoringdelete.Checked = False

            cbxloadplanplanner.Enabled = False
            cbxmonitoringpmc.Enabled = False
            cbxmonitoringppc.Enabled = False
            cbxoutputmonitoringdelete.Enabled = False
        End If
    End Sub


    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles rbothers.CheckedChanged
        If rbothers.Checked = True Then
            cbxloadingplanprod.Checked = True
            cbxloadingplanprod.Enabled = True
            cbxmatrixview.Enabled = True
            cbxoutputmonitoringview.Enabled = True
            cbxoutputmonitoringview.Checked = True
            cbxmatrixview.Checked = True


            cbxloadplanplanner.Checked = False
            cbxmatrix.Checked = False
            cbxmonitoringpmc.Checked = False
            cbxmonitoringppc.Checked = False
            cbxoutputmonitoredit.Checked = False
            cbxoutputmonitoringdelete.Checked = False


            cbxloadplanplanner.Enabled = False
            cbxmatrix.Enabled = False
            cbxmonitoringpmc.Enabled = False
            cbxmonitoringppc.Enabled = False
            cbxoutputmonitoredit.Enabled = False
            cbxoutputmonitoringdelete.Enabled = False
        End If
    End Sub

    Private Sub AddUser()
        Dim LoadPlanPPC As String
        Dim LoadPlanOther As String
        Dim DjMonitorPPC As String
        Dim DjMonitorPMC As String
        Dim OutputMonPPC As String
        Dim OutputMonProd As String
        Dim matrix As String
        Dim admin As String
        Dim matrixview As String
        Dim OutputMonDelete As String


        If cbxloadingplanprod.Checked = True Then
            LoadPlanOther = "ACCESS"
        Else
            LoadPlanOther = "DENIED"
        End If
        If cbxloadplanplanner.Checked = True Then
            LoadPlanPPC = "ACCESS"
        Else
            LoadPlanPPC = "DENIED"
        End If
        If cbxmatrix.Checked = True Then
            matrix = "ACCESS"
        Else
            matrix = "DENIED"
        End If
        If cbxmonitoringpmc.Checked = True Then
            DjMonitorPMC = "ACCESS"
        Else
            DjMonitorPMC = "DENIED"
        End If
        If cbxmonitoringppc.Checked = True Then
            DjMonitorPPC = "ACCESS"
        Else
            DjMonitorPPC = "DENIED"
        End If
        If cbxoutputmonitoredit.Checked = True Then
            OutputMonProd = "ACCESS"
        Else
            OutputMonProd = "DENIED"
        End If
        If cbxoutputmonitoringview.Checked = True Then
            OutputMonPPC = "ACCESS"
        Else
            OutputMonPPC = "DENIED"
        End If
        If cbxadmin.Checked = True Then
            admin = "ACCESS"
        Else
            admin = "DENIED"
        End If
        If cbxmatrixview.Checked = True Then
            matrixview = "ACCESS"
        Else
            matrixview = "DENIED"
        End If

        If cbxoutputmonitoringdelete.Checked = True Then
            OutputMonDelete = "ACCESS"
        Else
            OutputMonDelete = "DENIED"
        End If

        Dim dates As Date = Date.Now
        Dim strdate As String

        strdate = Format(dates, "MMM/dd/yyyy")
        'INSERT DATA
        sql.executequery("INSERT INTO USER_ACCOUNT (loading_plan_ppc,loading_plan_others,dj_monitoring_ppc,dj_monitoring_pmc,output_monitoring_view,output_monitoring_edit,matrix,userid,username,password,location,admin,status,date_time_login,day_active,matrix_view,Output_monitoring_delete)" & _
                         "VALUES('" & LoadPlanPPC & "','" & LoadPlanOther & "','" & DjMonitorPPC & "','" & DjMonitorPMC & "','" & OutputMonPPC & "','" & OutputMonProd & "','" & matrix & "','" & txtuserid.Text & "'," & _
                         "'" & txtusername.Text & "','" & encrypt.encode(txtpassword.Text) & "','" & cblocation.Text & "','" & admin & "','ACTIVE','" & strdate & "','0','" & matrixview & "','" & OutputMonDelete & "');")
        If sql.hasexception(True) Then Exit Sub
        MsgBox("User Successfully Added", MsgBoxStyle.Information, Title:="Add User")

    End Sub

    Private Sub clears()
        cbxadmin.Checked = False
        cbxloadingplanprod.Checked = False
        cbxloadplanplanner.Checked = False
        cbxmatrix.Checked = False
        cbxmonitoringpmc.Checked = False
        cbxmonitoringppc.Checked = False
        cbxoutputmonitoredit.Checked = False
        cbxoutputmonitoringview.Checked = False
        cbxoutputmonitoringdelete.Checked = False
        cbxmatrixview.Checked = False

        rbothers.Checked = False
        rbplannerpmc.Checked = False
        rbplannerppc.Checked = False
        rbproduction.Checked = False
        rbproductionleaders.Checked = False

        cblocation.SelectedIndex = -1

        txtuserid.Text = ""
        txtusername.Text = ""
        txtpassword.Text = ""

    End Sub

    Private Sub btnadduser_Click(sender As Object, e As EventArgs) Handles btnadduser.Click
        If cblocation.SelectedIndex <> -1 And txtpassword.Text <> "" And txtuserid.Text <> "" And txtusername.Text <> "" Then
            If cbxloadingplanprod.Checked <> False Or cbxadmin.Checked <> False Or cbxloadplanplanner.Checked <> False Or cbxmatrix.Checked <> False Or cbxmonitoringpmc.Checked <> False _
                Or cbxmonitoringppc.Checked <> False Or cbxoutputmonitoredit.Checked <> False Or cbxoutputmonitoringview.Checked <> False Then

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE userid='" & txtuserid.Text & "';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    MsgBox("User Already Registered!", MsgBoxStyle.Critical, Title:="User Added")
                Else
                    AddUser()
                    clears()
                End If
            Else
                MsgBox("Please Choose Responsibility!", MsgBoxStyle.Exclamation, Title:="Add User")
            End If
        Else
            MsgBox("All User Credentials are Required!", MsgBoxStyle.Exclamation, Title:="Add User")
        End If

    End Sub

    Private Sub txtuserid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtuserid.KeyPress
        If Not IsNumeric(e.KeyChar) Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub txtuserid_TextChanged(sender As Object, e As EventArgs) Handles txtuserid.TextChanged

    End Sub

    Private Sub cbxadmin_CheckedChanged(sender As Object, e As EventArgs) Handles cbxadmin.CheckedChanged

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cblocationupdate.SelectedIndexChanged

    End Sub

    Private Sub PictureBox9_Click(sender As Object, e As EventArgs) Handles PictureBox9.Click

    End Sub

    Private Sub GroupBox6_Enter(sender As Object, e As EventArgs) Handles GroupBox6.Enter

    End Sub

    Private Sub pbseeold_Click(sender As Object, e As EventArgs) Handles pbseeold.Click
        txtoldpass.PasswordChar = ""
        pbseeold.Visible = False
        pbhideold.Visible = True
    End Sub

    Private Sub pbhideold_Click(sender As Object, e As EventArgs) Handles pbhideold.Click
        txtoldpass.PasswordChar = "*"
        pbseeold.Visible = True
        pbhideold.Visible = False
    End Sub

    Private Sub pbseenew_Click(sender As Object, e As EventArgs) Handles pbseenew.Click
        txtnewpass.PasswordChar = ""
        pbseenew.Visible = False
        pbhidenew.Visible = True

    End Sub

    Private Sub pbhidenew_Click(sender As Object, e As EventArgs) Handles pbhidenew.Click
        txtnewpass.PasswordChar = "*"
        pbseenew.Visible = True
        pbhidenew.Visible = False
    End Sub

    Private Sub pbseeconfirm_Click(sender As Object, e As EventArgs) Handles pbseeconfirm.Click
        txtconfirmpass.PasswordChar = ""
        pbseeconfirm.Visible = False
        pbhideconfirm.Visible = True

    End Sub

    Private Sub pbhideconfirm_Click(sender As Object, e As EventArgs) Handles pbhideconfirm.Click
        txtconfirmpass.PasswordChar = "*"
        pbseeconfirm.Visible = True
        pbhideconfirm.Visible = False
    End Sub

    Private Sub lblmenu_Click(sender As Object, e As EventArgs) Handles lblmenu.Click

    End Sub

    Private Sub txtid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtid.KeyPress
        If Not IsNumeric(e.KeyChar) Then
            e.Handled = True
            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub ClearsUpdate()
        txtoldpass.Text = ""
        txtnewpass.Text = ""
        txtconfirmpass.Text = ""
        cbxupdatedjmonitorpmc.Checked = False
        cbxupdatedjmonitorppc.Checked = False
        cbxupdateloadplanother.Checked = False
        cbxupdateloadplanppc.Checked = False
        cbxupdatematrix.Checked = False
        cbxupdateoutputedit.Checked = False
        cbxupdateoutputview.Checked = False
        cbxupdatematrixview.Checked = False
    End Sub

    Private Sub ClearsEditUser()


        cblocation.SelectedIndex = -1
        txtid.Text = ""
        txtusernameupdate.Text = ""
        txtoldpass.Text = ""
        txtnewpass.Text = ""
        txtconfirmpass.Text = ""
        cbxupdatedjmonitorpmc.Checked = False
        cbxupdatedjmonitorppc.Checked = False
        cbxupdateloadplanother.Checked = False
        cbxupdateloadplanppc.Checked = False
        cbxupdatematrix.Checked = False
        cbxupdateoutputedit.Checked = False
        cbxupdateoutputview.Checked = False
        cbxupdateoutputdelete.Checked = False
        cbxmatrixview.Checked = False
        cblocationupdate.SelectedIndex = -1
        cbstatus.SelectedIndex = -1
        txtconfirmpass.Enabled = False
        txtoldpass.Enabled = False
        txtnewpass.Enabled = False
    End Sub

    Private Sub txtid_TextChanged(sender As Object, e As EventArgs) Handles txtid.TextChanged

    End Sub

    Private Sub btnupdateuser_Click(sender As Object, e As EventArgs) Handles btnupdateuser.Click
        If txtusernameupdate.Text <> "" Then
            If txtoldpass.Text <> "" And txtconfirmpass.Text <> "" And txtnewpass.Text <> "" Then
                UpdateUserDetails()
            Else
                If MsgBox("Do you Want To Update Status/Location Only?", vbYesNo + vbQuestion, Title:="Status Update") = vbYes Then
                    StatusUpdate()
                Else
                    MsgBox("Fill the data to Update user Pass!", MsgBoxStyle.Exclamation, Title:="Update Pass")
                End If
            End If
        Else
            MsgBox("Fill the data to Update User!", MsgBoxStyle.Exclamation, Title:="Update Pass")
        End If
    End Sub

    Private Sub SearchId()
        ClearsUpdate()
        Dim matrix As String
        Dim outputppc As String
        Dim outputother As String
        Dim loadppc As String
        Dim loadother As String
        Dim djmonitorppc As String
        Dim djmonitorpmc As String
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE userid='" & txtid.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then


            For Each ctruser As DataRow In sql.dbdt.Rows
                cblocationupdate.SelectedItem = ctruser("location")
                txtusernameupdate.Text = ctruser("username")
                cbstatus.SelectedItem = ctruser("status").ToString.Trim

                outputppc = ctruser("output_monitoring_view").ToString
                outputother = ctruser("output_monitoring_edit").ToString

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND matrix='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdatematrix.Checked = True
                Else
                    cbxupdatematrix.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND loading_plan_ppc='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdateloadplanppc.Checked = True
                Else
                    cbxupdateloadplanppc.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND loading_plan_others='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdateloadplanother.Checked = True
                Else
                    cbxupdateloadplanother.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND dj_monitoring_ppc='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdatedjmonitorppc.Checked = True
                Else
                    cbxupdatedjmonitorppc.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT  WHERE username='" & ctruser("username") & "' AND dj_monitoring_ppc='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdatedjmonitorppc.Checked = True
                Else
                    cbxupdatedjmonitorppc.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND dj_monitoring_pmc='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdatedjmonitorpmc.Checked = True
                Else
                    cbxupdatedjmonitorpmc.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND output_monitoring_view='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdateoutputview.Checked = True
                Else
                    cbxupdateoutputview.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND output_monitoring_edit='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdateoutputedit.Checked = True
                Else
                    cbxupdateoutputedit.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND matrix_view='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdatematrixview.Checked = True
                Else
                    cbxupdatematrixview.Checked = False
                End If

                sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & ctruser("username") & "' AND Output_monitoring_delete='ACCESS'")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount > 0 Then
                    cbxupdateoutputdelete.Checked = True
                Else
                    cbxupdateoutputdelete.Checked = False
                End If

                txtoldpass.Enabled = True
                txtnewpass.Enabled = True
                txtconfirmpass.Enabled = True
            Next
            MsgBox("User Found!", MsgBoxStyle.Information, Title:="update")


        Else

            MsgBox("User Not Found!", MsgBoxStyle.Exclamation, Title:="update")
            txtoldpass.Enabled = False
            txtusernameupdate.Text = ""
            txtnewpass.Enabled = False
            txtconfirmpass.Enabled = False
            cbstatus.SelectedIndex = -1
            cblocationupdate.SelectedIndex = -1
        End If
    End Sub

    Private Sub UpdateUserDetails()
        Dim decryp As String
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE userid='" & txtid.Text & "'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctruser As DataRow In sql.dbdt.Rows
                decryp = encrypt.decode(ctruser("password"))
            Next
        End If

        If txtconfirmpass.Text = txtnewpass.Text Then
            If decryp = txtoldpass.Text Then
                sql.executequery("UPDATE USER_ACCOUNT SET password='" & encrypt.encode(txtnewpass.Text).Trim & "', location='" & cblocationupdate.Text & "',status='" & cbstatus.Text & "' WHERE userid='" & txtid.Text & "';")
                If sql.hasexception(True) Then Exit Sub
                MsgBox("Data Successfully Updated", MsgBoxStyle.Information, Title:="Update")
                txtoldpass.Text = ""
                txtconfirmpass.Text = ""
                txtnewpass.Text = ""
            Else
                MsgBox("Old Password Does Not Match!", MsgBoxStyle.Exclamation, "Confirm pass")
                txtoldpass.Text = ""
            End If
        Else
            MsgBox("Confirm Password Does Not Match new Password!", MsgBoxStyle.Exclamation, "Confirm pass")
            txtconfirmpass.Text = ""
        End If

        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE userid='" & txtid.Text & "0" & "'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            If txtconfirmpass.Text = txtnewpass.Text Then
                If decryp = txtoldpass.Text Then
                    sql.executequery("UPDATE USER_ACCOUNT SET password='" & encrypt.encode(txtnewpass.Text).Trim & "', location='" & cblocationupdate.Text & "',status='" & cbstatus.Text & "' WHERE userid='" & txtid.Text & "0" & "';")
                    If sql.hasexception(True) Then Exit Sub
                    MsgBox("Data Successfully Updated", MsgBoxStyle.Information, Title:="Update")
                    txtoldpass.Text = ""
                    txtconfirmpass.Text = ""
                    txtnewpass.Text = ""
                Else
                    MsgBox("Old Password Does Not Match!", MsgBoxStyle.Exclamation, "Confirm pass")
                    txtoldpass.Text = ""
                End If
            Else
                MsgBox("Confirm Password Does Not Match new Password!", MsgBoxStyle.Exclamation, "Confirm pass")
                txtconfirmpass.Text = ""
            End If
        End If
    End Sub

    Private Sub StatusUpdate()
        sql.executequery("UPDATE USER_ACCOUNT SET status='" & cbstatus.Text & "', location='" & cblocationupdate.Text & "', date_time_login='" & Date.Now.ToShortDateString & "' WHERE userid='" & txtid.Text & "';")
        If sql.hasexception(True) Then Exit Sub
        MsgBox("Status Successfully Updated", MsgBoxStyle.Information, Title:="Update")

        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE userid='" & txtid.Text & "0" & "'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            sql.executequery("UPDATE USER_ACCOUNT SET status='" & cbstatus.Text & "', location='" & cblocationupdate.Text & "', date_time_login='" & Date.Now.ToShortDateString & "' WHERE userid='" & txtid.Text & "0" & "';")
            If sql.hasexception(True) Then Exit Sub
        End If
    End Sub


    Private Sub btnsearchid_Click(sender As Object, e As EventArgs) Handles btnsearchid.Click
        SearchId()
    End Sub

    Private Sub txtpassword_TextChanged(sender As Object, e As EventArgs) Handles txtpassword.TextChanged

    End Sub

    Private Sub txtoldpass_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtoldpass.KeyPress
        If Not Char.IsLetter(e.KeyChar) Then

            e.Handled = True

            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            Else
                MsgBox("Numbers and Special Character are not allowed!", MsgBoxStyle.Critical, Title:="Password")
            End If
        End If
    End Sub

    Private Sub txtoldpass_TextChanged(sender As Object, e As EventArgs) Handles txtoldpass.TextChanged

    End Sub

    Private Sub txtnewpass_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtnewpass.KeyPress
        If Not Char.IsLetter(e.KeyChar) Then

            e.Handled = True

            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            Else
                MsgBox("Letters Only allowed!", MsgBoxStyle.Exclamation, Title:="Password")
            End If
        End If
    End Sub

    Private Sub txtnewpass_TextChanged(sender As Object, e As EventArgs) Handles txtnewpass.TextChanged

    End Sub

    Private Sub txtconfirmpass_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtconfirmpass.KeyPress
        If Not Char.IsLetter(e.KeyChar) Then

            e.Handled = True

            If Asc(e.KeyChar) = 8 Then
                e.Handled = False
            Else
                MsgBox("Letters Only allowed!", MsgBoxStyle.Exclamation, Title:="Password")
            End If
        End If
    End Sub

    Private Sub txtconfirmpass_TextChanged(sender As Object, e As EventArgs) Handles txtconfirmpass.TextChanged

    End Sub

    Private Sub UpdateResponsibility()
        Dim updatematrix As String
        Dim updateloadppc As String
        Dim updateloadother As String
        Dim updatedjmonitorppc As String
        Dim updatedjmonitorpmc As String
        Dim updateoutputview As String
        Dim updateoutputedit As String
        Dim updateoutputdelete As String
        Dim updatematrixvew As String

        If cbxupdatedjmonitorpmc.Checked = True Then
            updatedjmonitorpmc = "ACCESS"
        Else
            updatedjmonitorpmc = "DENIED"
        End If

        If cbxupdatedjmonitorppc.Checked = True Then
            updatedjmonitorppc = "ACCESS"
        Else
            updatedjmonitorppc = "DENIED"
        End If

        If cbxupdateloadplanother.Checked = True Then
            updateloadother = "ACCESS"
        Else
            updateloadother = "DENIED"
        End If

        If cbxupdateloadplanppc.Checked = True Then
            updateloadppc = "ACCESS"
        Else
            updateloadppc = "DENIED"
        End If

        If cbxupdatematrix.Checked = True Then
            updatematrix = "ACCESS"
        Else
            updatematrix = "DENIED"
        End If


        If cbxupdateoutputedit.Checked = True Then
            updateoutputedit = "ACCESS"
        Else
            updateoutputedit = "DENIED"
        End If

        If cbxupdateoutputview.Checked = True Then
            updateoutputview = "ACCESS"
        Else
            updateoutputview = "DENIED"
        End If

        If cbxupdateoutputdelete.Checked = True Then
            updateoutputdelete = "ACCESS"
        Else
            updateoutputdelete = "DENIED"
        End If

        If cbxupdatematrixview.Checked = True Then
            updatematrixvew = "ACCESS"
        Else
            updatematrixvew = "DENIED"
        End If

        sql.executequery("UPDATE USER_ACCOUNT SET loading_plan_ppc='" & updateloadppc & "',loading_plan_others='" & updateloadother & "',dj_monitoring_ppc='" & updatedjmonitorppc & "',dj_monitoring_pmc='" & updatedjmonitorpmc & "'," & _
                         "output_monitoring_view='" & updateoutputview & "',output_monitoring_edit='" & updateoutputedit & "',matrix='" & updatematrix & "',matrix_view='" & updatematrixvew & "',Output_monitoring_delete='" & updateoutputdelete & "'" & _
                         "WHERE userid='" & txtid.Text & "';")
        If sql.hasexception(True) Then Exit Sub

        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE userid='" & txtid.Text & "0" & "'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            sql.executequery("UPDATE USER_ACCOUNT SET loading_plan_ppc='" & updateloadppc & "',loading_plan_others='" & updateloadother & "',dj_monitoring_ppc='" & updatedjmonitorppc & "',dj_monitoring_pmc='" & updatedjmonitorpmc & "'," & _
                         "output_monitoring_view='" & updateoutputview & "',output_monitoring_edit='" & updateoutputedit & "',matrix='" & updatematrix & "',matrix_view='" & updatematrixvew & "',Output_monitoring_delete='" & updateoutputdelete & "'" & _
                         "WHERE userid='" & txtid.Text & "0" & "';")
            If sql.hasexception(True) Then Exit Sub
        End If
        MsgBox("SuccessFully Updated!", MsgBoxStyle.Information, Title:="Update Responsibility")

    End Sub

    Private Sub btnupdateresponsibility_Click(sender As Object, e As EventArgs) Handles btnupdateresponsibility.Click
        If txtid.Text <> "" Then
            UpdateResponsibility()
        Else
            MsgBox("Search Account To Update", MsgBoxStyle.Exclamation, Title:="Update Respnsibility")
        End If
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub rbproductionleaders_CheckedChanged(sender As Object, e As EventArgs) Handles rbproductionleaders.CheckedChanged
        If rbproductionleaders.Checked = True Then
            cbxloadingplanprod.Checked = True
            cbxoutputmonitoringview.Checked = True
            cbxoutputmonitoredit.Checked = True
            cbxmatrixview.Checked = True
            cbxoutputmonitoringdelete.Checked = True
            cbxoutputmonitoredit.Enabled = True
            cbxloadingplanprod.Enabled = True
            cbxoutputmonitoringview.Enabled = True
            cbxmatrixview.Enabled = True
            cbxoutputmonitoringdelete.Enabled = True


            cbxloadplanplanner.Checked = False
            cbxmatrix.Checked = False
            cbxmonitoringpmc.Checked = False
            cbxmonitoringpmc.Enabled = False
            cbxmonitoringppc.Checked = False


            cbxloadplanplanner.Enabled = False
            cbxmonitoringpmc.Enabled = False
            cbxmonitoringppc.Enabled = False
        End If
    End Sub

   
    Private Sub cbxmonitoringpmc_CheckedChanged(sender As Object, e As EventArgs) Handles cbxmonitoringpmc.CheckedChanged

    End Sub

    Private Sub cbxmonitoringppc_CheckedChanged(sender As Object, e As EventArgs) Handles cbxmonitoringppc.CheckedChanged

    End Sub
End Class