Imports Microsoft.Office.Interop
Imports System.Data.DataTable

Public Class dj_monitoring_report
    Public fname As String
    Public idmodel As Integer
    Public modtype As String
    Public model As String
    Public tladj As String
    Public tlaqty As String
    Public subdj As String
    Public subqty As String
    Public assyno As String
    Public description As String
    Public djstat As String
    Public datemod As String
    Public djrel As String
    Public datecreate As String
    Public yearmod As String
    Public monthmod As String
    Public remarks As String
    Public prod As String
    Public combined As String
    Public datetimerel As String
    Public daterel As String
    Public relpop As String
    Public unrelpop As String
    Public mslstat As String
    Public verify As String
    Public proto As String
    Public pickrel As String
    Public username As String
    Public remarks_changed As String
    Public origremarks As String = ""
    Public num(cnt) As String
    Public cnt As Integer = 0
    Public stat As String
    Public inact As Integer
    Public formname As String = "dj_monitoring_report"


    Public sql As New dataclass
    Public sql2 As dataclass
    Dim thread As System.Threading.Thread
    Dim icount As Integer
    Dim xlapp As Excel.Application
    Dim xlworkbook As Excel.Workbook
    Dim xlworksheet As Excel.Worksheet
    Dim xlrange As Excel.Range
    Dim xlrow As Integer
    Dim strdestination As String

    Public index As Integer
    Public table As New DataTable
    Public bs As New BindingSource
    Public bsnew As New BindingSource

    Public selectedrow As DataGridViewRow
    Public cell As DataGridViewCell
    Private Sub DataFilt()
        table.Columns.Add("ID") '0
        table.Columns.Add("PROD") '1 
        table.Columns.Add("MODEL") '2
        table.Columns.Add("TLADJ") '3
        table.Columns.Add("TLA QTY") '4
        table.Columns.Add("SUBDJ") '5
        table.Columns.Add("SUB QTY") '6
        table.Columns.Add("ASSYLEVEL") '7
        table.Columns.Add("DESCRIPTION") '8
        table.Columns.Add("DJ STATUS") '9
        table.Columns.Add("REMARKS") '10
        table.Columns.Add("DATE RELEASED") '11
        table.Columns.Add("MSLSTATUS") '12
        table.Columns.Add("DATE MODIFIED") '13
        table.Columns.Add("MODEL TYPE") '14
        table.Columns.Add("PROCESS TYPE") '15
        table.Columns.Add("PROMODEL") '16
        table.Columns.Add("PMC NAME") '17
        table.Columns.Add("ACTIVE") '18
        table.Columns.Add("ID_LISTING") '19
        table.Columns.Add("SESSION") '20
        table.Columns.Add("COMBINED") '21
        table.Columns.Add("SET_ID") '22
        table.Columns.Add("RE_UPDATE") '23

        bs.DataSource = table
        bsnew.DataSource = table
        dgmain.DataSource = table

        dgmain.Columns(0).Visible = False
        dgmain.Columns(1).Visible = False
        dgmain.Columns(19).Visible = False
        dgmain.Columns(20).Visible = False
        dgmain.Columns(21).Visible = False
        dgmain.Columns(22).Visible = False
        dgmain.Columns(23).Visible = False

    End Sub

    Private Sub LoadImport()
        sql.executequery("SELECT * FROM IMPORTED WHERE SET_ID='1'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrimport As DataRow In sql.dbdt.Rows
                table.Rows.Add(ctrimport("ID_CODE"), "", ctrimport("MODEL"), ctrimport("TLA_DJ"), ctrimport("TLA_QTY"), ctrimport("SUB_DJ"), ctrimport("SUB_QTY"), ctrimport("ASSY_LEVEL"), _
                               ctrimport("DESCRIPTION"), ctrimport("DJ_STATUS"), ctrimport("REMARKS"), ctrimport("DATE_RELEASED"), ctrimport("MSL_STATUS"), ctrimport("DATE_MODIFIED"), _
                               ctrimport("MODEL_TYPE"), ctrimport("PROCESS_TYPE"), ctrimport("PROMODEL"), ctrimport("PMC_NAME"), ctrimport("ACTIVE"), ctrimport("ID_LISTING"), ctrimport("SESSION"), ctrimport("COMBINED"), ctrimport("SET_ID"), ctrimport("RE_UPDATE"))
            Next
        Else
            MsgBox("No Imported Data!", MsgBoxStyle.Exclamation, Title:="IMPORT")
        End If
    End Sub

    Private Sub SaveImported()

        For x As Integer = 0 To dgmain.Rows.Count - 1
            sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ ='" & dgmain.Rows(x).Cells(5).Value & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount = 0 Then
                sql.executequery("INSERT INTO IMPORTED (MODEL,TLA_DJ,TLA_QTY,SUB_DJ,SUB_QTY,ASSY_LEVEL,DESCRIPTION,DJ_STATUS,REMARKS,DATE_RELEASED,MSL_STATUS,DATE_MODIFIED,MODEL_TYPE,PROCESS_TYPE,PROMODEL,PMC_NAME,ACTIVE,ID_LISTING,SESSION,COMBINED,SET_ID,ID_MODEL)" & _
                                 "VALUES('" & dgmain.Rows(x).Cells(2).Value & "','" & dgmain.Rows(x).Cells(3).Value & "','" & dgmain.Rows(x).Cells(4).Value & "','" & dgmain.Rows(x).Cells(5).Value & "'," & _
                                 "'" & dgmain.Rows(x).Cells(6).Value & "','" & dgmain.Rows(x).Cells(7).Value & "','" & dgmain.Rows(x).Cells(8).Value & "','" & dgmain.Rows(x).Cells(9).Value & "'," & _
                                 "'" & dgmain.Rows(x).Cells(10).Value & "','" & dgmain.Rows(x).Cells(11).Value & "','" & dgmain.Rows(x).Cells(12).Value & "','" & dgmain.Rows(x).Cells(13).Value & "'," & _
                                 "'" & dgmain.Rows(x).Cells(14).Value & "','" & dgmain.Rows(x).Cells(15).Value & "','" & dgmain.Rows(x).Cells(16).Value & "','" & dgmain.Rows(x).Cells(17).Value & "'," & _
                                 "'" & dgmain.Rows(x).Cells(18).Value & "','" & dgmain.Rows(x).Cells(19).Value & "','" & dgmain.Rows(x).Cells(20).Value & "','" & dgmain.Rows(x).Cells(21).Value & "','1','" & dgmain.Rows(x).Cells(0).Value & "')")
                If sql.hasexception(True) Then Exit Sub
            End If
        Next
    End Sub

    Private Sub UpdateImported()
        Dim dateconv As String
        dateconv = Date.Now
        sql.executequery("UPDATE IMPORTED SET DJ_STATUS = '" & stat & "',SET_ID='0',DATE_MODIFIED='" & dateconv & "',MSL_STATUS='" & dgmain.Rows(index).Cells(12).Value & "'" & _
                         "WHERE SUB_DJ='" & dgmain.Rows(index).Cells(5).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        stat = ""
    End Sub

    Private Sub DataAccess()
        sql.executequery("SELECT * FROM USER_ACCOUNT WHERE username='" & login_form.username & "' AND dj_monitoring_pmc='ACCESS'")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            tsladd.Enabled = False
            tsdjcomplet.Enabled = False
            tslnpi.Enabled = False
            tslmsl.Enabled = False
        Else
            tslimport.Enabled = False
        End If
    End Sub

    Private Sub dj_monitoring_report_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CheckForIllegalCrossThreadCalls = False
        DataFilt()
        ssusername.Text = login_form.username
        ssdate.Text = Date.Now
        'ControlBox = False
        DataAccess()
        LoadImport()
        dgmain.ScrollBars = ScrollBars.Both

    End Sub

    Sub LoadData()
        Try

        
        Dim rowcount As Integer = 0
        Dim comstr As String = ""
        tststatus.Text = "Importing......"
        Label1.Text = rowcount & " Loading records...."

        For xlrow = 2 To xlrange.Rows.Count
            If xlrange.Cells(xlrow, 9).Text = "Unreleased".ToString Then
                If xlrange.Cells(xlrow, 22).text = "For Plan".ToString Or xlrange.Cells(xlrow, 22).text = "for plan" Or xlrange.Cells(xlrow, 22).text = "For plan" Or _
                     xlrange.Cells(xlrow, 22).text = "for Plan" Or xlrange.Cells(xlrow, 22).text = "ForPlan" Or xlrange.Cells(xlrow, 22).text = "FOR PLAN" Then
                    If xlrange.Cells(xlrow, 7).Text = "AI/SMT".ToString Or xlrange.Cells(xlrow, 7).Text = "ai/smt".ToString Then
                        'identify if DJ is already Imported if yes then it will not display
                        sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ='" & xlrange.Cells(xlrow, 8).text & "';")
                        If sql.hasexception(True) Then Exit Sub
                        If sql.recordcount = 0 Then
                            'loop to identify if data is already gathered
                            comstr = xlrange.Cells(xlrow, 19).text & "\" & xlrange.Cells(xlrow, 20).text & "\" & xlrange.Cells(xlrow, 3).text & "\" & xlrange.Cells(xlrow, 8).text
                            'MsgBox(comstr)
                            sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE combined='" & comstr & "';")
                            If sql.hasexception(True) Then Exit Sub
                            If sql.recordcount = 0 Then
                                tststatus.Text = "Importing......"
                                rowcount += 1
                                Label1.Text = rowcount & " Loading records...."
                                sql.executequery("SELECT * FROM MODELS WHERE MODEL ='" & xlrange.Cells(xlrow, 19).text & "';")
                                If sql.hasexception(True) Then Exit Sub
                                If sql.recordcount > 0 Then
                                    For Each r As DataRow In sql.dbdt.Rows
                                        sql.executequery("SELECT TOP 1 * FROM MATRIX WHERE ORACLE_ASSY ='" & xlrange.Cells(xlrow, 3).text & "';")
                                        'sql.executequery("SELECT * FROM MATRIX WHERE ORACLE_ASSY ='" & xlrange.Cells(xlrow, 3).text & "';")
                                        If sql.hasexception(True) Then Exit Sub
                                        If sql.recordcount > 0 Then
                                            For Each q As DataRow In sql.dbdt.Rows
                                                table.Rows.Add(r("ID"), xlrange.Cells(xlrow, 6).text, xlrange.Cells(xlrow, 19).text, xlrange.Cells(xlrow, 20).text, xlrange.Cells(xlrow, 21).text, _
                                                                xlrange.Cells(xlrow, 8).text, xlrange.Cells(xlrow, 12).text, xlrange.Cells(xlrow, 3).text, xlrange.Cells(xlrow, 4).text, _
                                                                xlrange.Cells(xlrow, 9).text, xlrange.Cells(xlrow, 14).text, xlrange.Cells(xlrow, 10).text, "For Update", xlrange.Cells(xlrow, 1).text, r("PROCAT"), _
                                                                q("PROCESS"), r("PROMODEL"), ssusername.Text, r("MODEL_TYPE"), "", "", fname)
                                            Next
                                        Else
                                            table.Rows.Add(r("ID"), xlrange.Cells(xlrow, 6).text, xlrange.Cells(xlrow, 19).text, xlrange.Cells(xlrow, 20).text, xlrange.Cells(xlrow, 21).text, _
                                                              xlrange.Cells(xlrow, 8).text, xlrange.Cells(xlrow, 12).text, xlrange.Cells(xlrow, 3).text, xlrange.Cells(xlrow, 4).text, _
                                                              xlrange.Cells(xlrow, 9).text, xlrange.Cells(xlrow, 14).text, xlrange.Cells(xlrow, 10).text, "For Update", xlrange.Cells(xlrow, 1).text, r("PROCAT"), _
                                                              "No record found in data base", r("PROMODEL"), ssusername.Text, r("MODEL_TYPE"), "", "", fname)
                                        End If
                                    Next
                                Else
                                    For Each q As DataRow In sql.dbdt.Rows
                                        table.Rows.Add("0", xlrange.Cells(xlrow, 6).text, xlrange.Cells(xlrow, 19).text, xlrange.Cells(xlrow, 20).text, xlrange.Cells(xlrow, 21).text, _
                                                                    xlrange.Cells(xlrow, 8).text, xlrange.Cells(xlrow, 12).text, xlrange.Cells(xlrow, 3).text, xlrange.Cells(xlrow, 4).text, _
                                                                    xlrange.Cells(xlrow, 9).text, xlrange.Cells(xlrow, 14).text, xlrange.Cells(xlrow, 10).text, "For Update", xlrange.Cells(xlrow, 1).text, "0", _
                                                                    q("PROCESS"), "0", ssusername.Text, "", "", "", fname)
                                    Next
                                End If
                            Else
                                'MsgBox("value found")
                            End If

                        Else


                            'IDENTIFY FOR REUPDATE
                            ''1st identify if its already for in listing report if none, only update the remarks
                                If xlrange.Cells(xlrow, 23).text = "Re update" Or xlrange.Cells(xlrow, 23).text = "Re Update".ToString Or xlrange.Cells(xlrow, 23).text = "ReUpdate".ToString _
                                    Or xlrange.Cells(xlrow, 23).text = "Reupdate".ToString Or xlrange.Cells(xlrow, 23).text = "REUPDATE".ToString Or xlrange.Cells(xlrow, 23).text = "re update".ToString _
                                    Or xlrange.Cells(xlrow, 23).text = "reupdate".ToString Then
                                    sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ='" & xlrange.Cells(xlrow, 8).text & "';")
                                    If sql.hasexception(True) Then Exit Sub
                                    For Each ctrimport As DataRow In sql.dbdt.Rows
                                        'if 0 then SUB DJ already Loaded
                                        If ctrimport("SET_ID") = "0" Then
                                            sql.executequery("UPDATE IMPORTED SET REMARKS='" & xlrange.Cells(xlrow, 14).text & "',RE_UPDATE='RE UPDATE'" &
                                                             "WHERE SUB_DJ='" & xlrange.Cells(xlrow, 8).text & "'")
                                            If sql.hasexception(True) Then Exit Sub
                                            'table.Rows.Clear()
                                            'sql.executequery("SELECT * FROM IMPORTED WHERE SET_ID='0';")
                                            'If sql.hasexception(True) Then Exit Sub
                                            'For Each ctrimp As DataRow In sql.dbdt.Rows
                                            '    table.Rows.Add(ctrimp("ID_MODEL"), "", ctrimp("MODEL"), ctrimp("TLA_DJ"), ctrimp("TLA_QTY"), ctrimp("SUB_DJ"), ctrimp("SUB_QTY"), ctrimp("ASSY_LEVEL"), ctrimp("DESCRIPTION"), _
                                            '                   ctrimp("DJ_STATUS"), ctrimp("REMARKS"), ctrimp("DATE_RELEASED"), ctrimp("MSL_STATUS"), ctrimp("DATE_MODIFIED"), ctrimp("MODEL_TYPE"), ctrimp("PROCESS_TYPE"), _
                                            '                   ctrimp("PROMODEL"), ctrimp("PMC_NAME"), ctrimp("ACTIVE"), ctrimp("ID_LISTING"), ctrimp("SESSION"), ctrimp("COMBINED"), ctrimp("SET_ID"), ctrimp("RE_UPDATE"))
                                            'Next
                                        Else
                                            sql.executequery("UPDATE IMPORTED SET REMARKS='" & xlrange.Cells(xlrow, 14).text & "',RE_UPDATE='RE UPDATE'" &
                                                             "WHERE SUB_DJ='" & xlrange.Cells(xlrow, 8).text & "'")
                                            If sql.hasexception(True) Then Exit Sub
                                            table.Rows.Clear()
                                            sql.executequery("SELECT * FROM IMPORTED WHERE SET_ID='1';")
                                            If sql.hasexception(True) Then Exit Sub
                                            For Each ctrimp As DataRow In sql.dbdt.Rows
                                                table.Rows.Add(ctrimp("ID_MODEL"), "", ctrimp("MODEL"), ctrimp("TLA_DJ"), ctrimp("TLA_QTY"), ctrimp("SUB_DJ"), ctrimp("SUB_QTY"), ctrimp("ASSY_LEVEL"), ctrimp("DESCRIPTION"), _
                                                               ctrimp("DJ_STATUS"), ctrimp("REMARKS"), ctrimp("DATE_RELEASED"), ctrimp("MSL_STATUS"), ctrimp("DATE_MODIFIED"), ctrimp("MODEL_TYPE"), ctrimp("PROCESS_TYPE"), _
                                                               ctrimp("PROMODEL"), ctrimp("PMC_NAME"), ctrimp("ACTIVE"), ctrimp("ID_LISTING"), ctrimp("SESSION"), ctrimp("COMBINED"), ctrimp("SET_ID"), ctrimp("RE_UPDATE"))
                                            Next

                                        End If
                                    Next
                                End If
                        End If
                    End If
                End If
            End If
        Next

        'to get last save data
        'sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID='newadd' AND username='" & ssusername.Text & "';")
        sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID='newadd';")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctr As DataRow In sql.dbdt.Rows
                sql.executequery("SELECT * FROM IMPORTED WHERE SUB_DJ LIKE '%" & ctr("dj_no") & "%';")
                If sql.hasexception(True) Then Exit Sub
                If sql.recordcount = 0 Then
                    sql.executequery("SELECT TOP 1* FROM MODELS WHERE MODEL='" & ctr("Model") & "';")
                    If sql.hasexception(True) Then Exit Sub
                    If sql.recordcount > 0 Then
                        Label1.Text = rowcount & " Loading records...."
                        For Each q As DataRow In sql.dbdt.Rows
                            sql.executequery("SELECT TOP 1* FROM MATRIX WHERE MODEL='" & ctr("Model") & "' AND ORACLE_ASSY='" & ctr("assy_no") & "';")
                            If sql.hasexception(True) Then Exit Sub
                            If sql.recordcount > 0 Then
                                For Each x As DataRow In sql.dbdt.Rows
                                    table.Rows.Add(ctr("ID_models"), ctr("prod"), ctr("Model"), ctr("tla_dj"), ctr("tla_qty"), ctr("dj_no"), ctr("start_qty"), ctr("assy_no"), ctr("Description"), _
                                                    ctr("status"), ctr("remarks"), "", ctr("MSLStatus"), ctr("datemodified"), q("PROMODEL"), x("PROCESS"), q("PROCAT"), "", "", ctr("ID"), ctr("sessionID"))
                                Next
                            Else
                                table.Rows.Add(ctr("ID_models"), ctr("prod"), ctr("Model"), ctr("tla_dj"), ctr("tla_qty"), ctr("dj_no"), ctr("start_qty"), ctr("assy_no"), ctr("Description"), _
                                                ctr("status"), ctr("remarks"), "", ctr("MSLStatus"), ctr("datemodified"), q("PROMODEL"), "No record found in data base", q("PROCAT"), "", "", ctr("ID"), ctr("sessionID"))
                            End If
                        Next
                    End If
                End If
            Next
        End If

        'change color

        Label1.Text = " Saving Imported File..."
        SaveImported()
        MsgBox("Import Excel Done!!", vbInformation, Title:="Importing")
        tststatus.Text = "Ready"
            dgmain.ScrollBars = ScrollBars.Both
        Panel1.Hide()

        xlworkbook.Close()
        xlapp.Quit()
        releasedobject(xlapp)
        releasedobject(xlworksheet)
            releasedobject(xlworkbook)
        Catch ex As Exception
            xlworkbook.Close()
            xlapp.Quit()
            releasedobject(xlapp)
            releasedobject(xlworksheet)
            releasedobject(xlworkbook)
            MsgBox(ex.Message, MsgBoxStyle.Critical, Title:="Export")
        End Try
    End Sub

    Private Sub tslimport_Click(sender As Object, e As EventArgs) Handles tslimport.Click

        Dim ctr As Integer = 0
        With OpenFileDialog1
            .Filter = "EXCEL OFFICE | *.xlsm"
            .FileName = String.Empty
            .InitialDirectory = login_form.mopath
            .ShowDialog()
            strdestination = .FileName
        End With
        fname = IO.Path.GetFileNameWithoutExtension(strdestination)
        Try
            For x As Integer = 0 To dgmain.Rows.Count - 1
                If fname = dgmain.Rows(x).Cells(21).Value Then
                    ctr += 1
                End If
            Next
        Catch ex As Exception

        End Try
        
        If ctr > 0 Then
            If MsgBox("Sub DJ's Already Imported Do you Still Want to Continue?", vbYesNo + vbQuestion, Title:="Import") = vbYes Then
                If strdestination <> String.Empty Then
                    xlapp = New Excel.Application
                    xlworkbook = xlapp.Workbooks.Open(strdestination)
                    xlworksheet = xlworkbook.Sheets(1)
                    xlrange = xlworksheet.UsedRange
                    thread = New System.Threading.Thread(AddressOf LoadData)
                    Panel1.Show()
                    thread.Start()


                End If
            End If
        Else
            If strdestination <> String.Empty Then
                xlapp = New Excel.Application
                xlworkbook = xlapp.Workbooks.Open(strdestination)
                xlworksheet = xlworkbook.Sheets(1)
                xlrange = xlworksheet.UsedRange
                thread = New System.Threading.Thread(AddressOf LoadData)
                Panel1.Show()
                thread.Start()



            End If
        End If

        ctr = 0
        
    End Sub

    Private Sub releasedobject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        End Try
        GC.Collect()
    End Sub


    Private Sub foldername()
        Dim dgname As String
        If table.Rows.Count > 0 Then
            For ctr As Integer = 0 To dgmain.Rows.Count - 1
                'For Each file As String In My.Computer.FileSystem.GetFiles("\\phapplagstorage\MPC$\MSL-CSV FILE\ORACLE MSL")
                For Each file As String In My.Computer.FileSystem.GetFiles("C:\Users\NollyBoyLopez\OneDrive - Advanced Energy Industries, Inc\Desktop\TRY")
                    Dim filename As String = My.Computer.FileSystem.GetName(file)
                    'MsgBox(filename)
                    On Error Resume Next
                    dgname = "EMR_STATION_" & dgmain.Rows(ctr).Cells(2).Value.ToString & "_" & dgmain.Rows(ctr).Cells(3).Value.ToString & ".xlsx"
                    'MsgBox(dgname)
                    If dgmain.Rows(ctr).Cells(12).Value <> "MSL FOUND" Then
                        If filename = dgname Then
                            dgmain.Rows(ctr).Cells(12).Value = "MSL FOUND"
                        Else
                            dgmain.Rows(ctr).Cells(12).Value = "MSL NOT FOUND"
                        End If
                    End If
                Next
            Next
            MsgBox("MSL tracker Done!!!", vbInformation)
        Else
            MsgBox("No Data To Track MSL Pleased Import Data First!", vbCritical)
        End If
    End Sub

    Private Sub tsmsl_Click(sender As Object, e As EventArgs)
        foldername()
    End Sub

    Private Sub save_listing_report()
        sql.executequery("INSERT INTO LISTING_REPORT_TEST(ID_Models,Modeltype,Model,tla_dj,tla_qty,dj_no,start_qty,assy_no,Description,status,datemodified,date,Yearmodified,Monthmodified,remarks,Original_remarks,username,prod,combined,sessionID,releasedpopup,unreleasedpopup,MSLStatus,verifyloaddj,dateandtimereleased,datereleased,ID_IMPORTED)" & _
                         "VALUES('" & idmodel & "','" & modtype & "','" & model & "','" & tladj & "','" & tlaqty & "','" & subdj & "','" & subqty & "','" & assyno & "','" & description & "','" & djstat & "','" & datemod & "','" & datecreate & "','" & yearmod & "','" & monthmod & "','" & remarks & "','" & origremarks & "','" & username & "','" & prod & "','" & combined & "','released','For update', " & _
                         "'For Released','MSL FOUND','No','" & datetimerel & "','" & daterel & "','" & dgmain.Rows(index).Cells(0).Value & "');")
        If sql.hasexception(True) Then Exit Sub
        MsgBox("DJ Successfully Released!", vbOK + vbInformation)
    End Sub

    Private Sub save_cancel()
        sql.executequery("INSERT INTO LISTING_REPORT_TEST(ID_Models,Modeltype,Model,tla_dj,tla_qty,dj_no,start_qty,assy_no,Description,status,datemodified,date,Yearmodified,Monthmodified,remarks,Original_remarks,username,prod,combined,sessionID,releasedpopup,unreleasedpopup,MSLStatus,verifyloaddj,dateandtimereleased,datereleased)" & _
                         "VALUES('" & idmodel & "','" & modtype & "','" & model & "','" & tladj & "','" & tlaqty & "','" & subdj & "','" & subqty & "','" & assyno & "','" & description & "','" & djstat & "','" & datemod & "','" & datecreate & "','" & yearmod & "','" & monthmod & "','" & remarks & "','" & origremarks & "','" & username & "','" & prod & "','" & combined & "','cancelled','', " & _
                         "'','','No','" & datetimerel & "','" & daterel & "');")
        If sql.hasexception(True) Then Exit Sub
        MsgBox("DJ Successfully! " & stat, vbOK + vbInformation)
    End Sub

    Private Sub update_report()
        sql.executequery("UPDATE LISTING_REPORT_TEST SET tla_dj= '" & tladj & "',tla_qty ='" & tlaqty & "' ,start_qty='" & subqty & "', datemodified='" & datemod & "', date='" & datecreate & "',Yearmodified='" & yearmod & "'," & _
                         "Monthmodified='" & monthmod & "',status='Released',dateandtimereleased='" & datetimerel & "',datereleased='" & daterel & "',sessionID='released',releasedpopup='For update',unreleasedpopup='For released',verifyloaddj='No',MSLStatus='MSL FOUND' " & _
                         "WHERE ID='" & dgmain.Rows(index).Cells(19).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        MsgBox("DJ Successfully Released!", vbOK + vbInformation)
    End Sub

    Private Sub update_cancel()
        sql.executequery("UPDATE LISTING_REPORT_TEST SET tla_dj= '" & tladj & "',tla_qty ='" & tlaqty & "', start_qty='" & subqty & "', datemodified='" & datemod & "', date='" & datecreate & "',Yearmodified='" & yearmod & "'," & _
                         "Monthmodified='" & monthmod & "',status='" & djstat & "',dateandtimereleased=' ',datereleased=' ',sessionID='Cancelled' " & _
                         "WHERE ID='" & dgmain.Rows(index).Cells(19).Value & "';")
        If sql.hasexception(True) Then Exit Sub
        MsgBox("DJ Successfully! " & stat, vbOK + vbInformation)
    End Sub

    Private Sub dgmain_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgmain.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub dgmain_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgmain.CellFormatting
        'Try
            For Each row As DataGridViewRow In dgmain.Rows

                If row.Cells(12).Value.ToString = "MSL FOUND" Then
                    row.Cells(12).Style.BackColor = Color.Green
                End If
                If row.Cells(23).Value.ToString = "RE UPDATE" Then
                row.DefaultCellStyle.BackColor = Color.Pink
                End If
                'End If
            Next
        'Catch ex As Exception

        'End Try
    End Sub

    Private Sub ToolStripLabel1_MouseEnter(sender As Object, e As EventArgs) Handles tsladd.MouseEnter
        tsladd.BackColor = Color.DeepSkyBlue
        tsladd.ForeColor = Color.White
    End Sub

    Private Sub ToolStripLabel1_MouseLeave(sender As Object, e As EventArgs) Handles tsladd.MouseLeave
        tsladd.BackColor = Color.LightGray
        tsladd.ForeColor = Color.Black
    End Sub


    Private Sub tslrefresh_MouseEnter(sender As Object, e As EventArgs) Handles tslrefresh.MouseEnter
        tslrefresh.BackColor = Color.DeepSkyBlue
        tslrefresh.ForeColor = Color.White
    End Sub

    Private Sub tslrefresh_MouseLeave(sender As Object, e As EventArgs) Handles tslrefresh.MouseLeave
        tslrefresh.BackColor = Color.LightGray
        tslrefresh.ForeColor = Color.Black
    End Sub

    Private Sub tslupload_MouseEnter(sender As Object, e As EventArgs) Handles tslupload.MouseEnter
        tslupload.BackColor = Color.DeepSkyBlue
        tslupload.ForeColor = Color.White
    End Sub

    Private Sub tslupload_MouseLeave(sender As Object, e As EventArgs) Handles tslupload.MouseLeave
        tslupload.BackColor = Color.LightGray
        tslupload.ForeColor = Color.Black
    End Sub

    Private Sub tslmsl_Click(sender As Object, e As EventArgs) Handles tslmsl.Click
        foldername()
        Try
            For x As Integer = 0 To dgmain.Rows.Count - 1
                sql.executequery("UPDATE IMPORTED SET MSL_STATUS='" & dgmain.Rows(x).Cells(12).Value & "'" & _
                        "WHERE SUB_DJ='" & dgmain.Rows(x).Cells(5).Value & "';")
                If sql.hasexception(True) Then Exit Sub

            Next
            
        Catch ex As Exception

        End Try
        
    End Sub

    Private Sub tslmsl_MouseEnter(sender As Object, e As EventArgs) Handles tslmsl.MouseEnter
        tslmsl.BackColor = Color.DeepSkyBlue
        tslmsl.ForeColor = Color.White
    End Sub

    Private Sub tslmsl_MouseLeave(sender As Object, e As EventArgs) Handles tslmsl.MouseLeave
        tslmsl.BackColor = Color.LightGray
        tslmsl.ForeColor = Color.Black
    End Sub

    Private Sub tsexport_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub tslexport_MouseEnter(sender As Object, e As EventArgs) Handles tslexport.MouseEnter
        tslexport.BackColor = Color.DeepSkyBlue
        tslexport.ForeColor = Color.White
    End Sub

    Private Sub tslexport_MouseLeave(sender As Object, e As EventArgs) Handles tslexport.MouseLeave
        tslexport.BackColor = Color.LightGray
        tslexport.ForeColor = Color.Black
    End Sub

    Private Sub tslnpi_MouseEnter(sender As Object, e As EventArgs) Handles tslnpi.MouseEnter
        tslnpi.BackColor = Color.DeepSkyBlue
        tslnpi.ForeColor = Color.White
    End Sub

    Private Sub tslnpi_MouseLeave(sender As Object, e As EventArgs) Handles tslnpi.MouseLeave
        tslnpi.BackColor = Color.LightGray
        tslnpi.ForeColor = Color.Black
    End Sub


    Private Sub tslimport_MouseEnter(sender As Object, e As EventArgs) Handles tslimport.MouseEnter
        tslimport.BackColor = Color.DeepSkyBlue
        tslimport.ForeColor = Color.White
    End Sub

    Private Sub tslimport_MouseLeave(sender As Object, e As EventArgs) Handles tslimport.MouseLeave
        tslimport.BackColor = Color.LightGray
        tslimport.ForeColor = Color.Black
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs)
        save_listing_report()
    End Sub

    Private Sub tslclose_MouseEnter(sender As Object, e As EventArgs) Handles tslclose.MouseEnter
        tslclose.BackColor = Color.DeepSkyBlue
        tslclose.ForeColor = Color.White
    End Sub

    Private Sub tslclose_Mouseleave(sender As Object, e As EventArgs) Handles tslclose.MouseLeave
        tslclose.BackColor = Color.LightGray
        tslclose.ForeColor = Color.Black
    End Sub

    Private Sub tsdjcomplet_MouseEnter(sender As Object, e As EventArgs) Handles tsdjcomplet.MouseEnter
        tsdjcomplet.BackColor = Color.DeepSkyBlue
        tsdjcomplet.ForeColor = Color.White
    End Sub

    Private Sub tsdjcomplet_MouseLeave(sender As Object, e As EventArgs) Handles tsdjcomplet.MouseLeave
        tsdjcomplet.BackColor = Color.LightGray
        tsdjcomplet.ForeColor = Color.Black
    End Sub

    Private Sub dgmain_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub ToolStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip1.ItemClicked

    End Sub

    Private Sub dgmain_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellClick, dgmain.CellContentClick
        dgmain.ContextMenuStrip = ContextMenuStrip2
        'cnt += 1
        Try
            index = e.RowIndex
            'MsgBox(index)
            selectedrow = dgmain.Rows(index)
            'If dgmain.Rows(index).Cells(18).Value = "INACTIVE" Then
            '    inact = 1
            'Else
            'columns value
            inact = 0
            idmodel = selectedrow.Cells(0).Value
            prod = selectedrow.Cells(1).Value
            model = selectedrow.Cells(2).Value
            tladj = selectedrow.Cells(3).Value
            tlaqty = selectedrow.Cells(4).Value
            subdj = selectedrow.Cells(5).Value
            assyno = selectedrow.Cells(7).Value
            description = selectedrow.Cells(8).Value
            djstat = selectedrow.Cells(9).Value
            'txtremarks.Text = selectedrow.Cells(10).Value
            djrel = selectedrow.Cells(11).Value
            mslstat = selectedrow.Cells(12).Value
            modtype = selectedrow.Cells(14).Value
            txtremarks.Text = selectedrow.Cells(10).Value
            remarks = selectedrow.Cells(10).Value
            username = login_form.username
            'for data in database
            combined = selectedrow.Cells(2).Value & "\" & selectedrow.Cells(3).Value & "\" & selectedrow.Cells(7).Value & "\" & selectedrow.Cells(5).Value
            'MsgBox(yearmod)
            'MsgBox("ID MODEL:" & idmodel & ",PROD:" & prod & ",COMBINED:" & combined)

            'End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub tslnpi_Click(sender As Object, e As EventArgs) Handles tslnpi.Click
        add_npi_form.ShowDialog()
    End Sub

    Private Sub dgmain_KeyDown(sender As Object, e As KeyEventArgs) Handles dgmain.KeyDown
        'If inact = 0 Then

        If e.Control = True And e.KeyCode = Keys.C Then
            If dgmain.Rows(index).Cells(12).Value.ToString = "MSL FOUND" Then
                dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Red
                dgmain.ContextMenuStrip = ContextMenuStrip1
            Else
                MsgBox("Before Editing, Checked MSL Data!!", vbCritical, Title:="Error In MSL Data!!")
            End If
        End If

        If e.Control = True And e.KeyCode = Keys.Z Then
            dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Black
            dgmain.ContextMenuStrip = ContextMenuStrip2
        End If

        If e.Control = True And e.KeyCode = Keys.F Then
            filter_form.Show()
        End If
        'End If

    End Sub

    Private Sub tslclose_Click(sender As Object, e As EventArgs) Handles tslclose.Click
        If MsgBox("Do Your Really Want To Close This Form?", vbYesNo + vbQuestion) = vbYes Then
            table.Rows.Clear()
            main_form.Show()
            Me.Close()

        End If
    End Sub

    Private Sub tslrefresh_Click(sender As Object, e As EventArgs) Handles tslrefresh.Click
        'table.Rows.Clear()
        'DataFilt()
    End Sub
    Private Sub tsladd_Click(sender As Object, e As EventArgs) Handles tsladd.Click
        add_listing_form.ShowDialog()
    End Sub
    Private Sub RELEASEDToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RELEASEDToolStripMenuItem.Click
        If dgmain.Rows(index).Cells(12).Value = "MSL FOUND" Then
            Dim result As MsgBoxResult = MsgBox("Do You Want to Change The Sub Qty Before Releasing?", vbYesNoCancel + vbQuestion, Title:="Sub Qty Change")
            sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID='" & dgmain.Rows(index).Cells(20).Value & "' AND username='" & ssusername.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                If result = MsgBoxResult.Yes Then
                    subqty_form.ShowDialog()
                    'MsgBox("Releasing Of DJ Done!", vbInformation)
                    cnt = 0
                    update_report()
                    'dgmain.Rows.RemoveAt(index)
                    stat = "Released"
                    UpdateImported()
                    table.Rows.RemoveAt(index)
                    Try
                        index = 0
                        dgmain.CurrentCell = dgmain.Rows(index).Cells(2)
                    Catch ex As Exception

                    End Try
                ElseIf result = MsgBoxResult.No Then

                    dgmain.Rows(index).Cells(9).Value = "Released"
                    datemod = Date.Now.ToShortDateString
                    'declare variable
                    dgmain.Rows(index).Cells(13).Value = datemod
                    datecreate = Date.Now.ToString
                    monthmod = MonthName(Month(dgmain.Rows(index).Cells(13).Value)).ToUpper
                    yearmod = Year(dgmain.Rows(index).Cells(13).Value)
                    djstat = "Released"
                    subqty = dgmain.Rows(index).Cells(6).Value
                    datetimerel = Date.Now.ToString
                    daterel = Date.Now.ToShortDateString
                    'MsgBox("Releasing Of DJ Done!", vbOK + vbInformation, Title:="Relased Done!")
                    dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Red
                    update_report()
                    cnt = 0
                    'dgmain.Rows.RemoveAt(index)
                    stat = "Released"
                    UpdateImported()
                    table.Rows.RemoveAt(index)
                    Try

                    Catch ex As Exception
                        index = 0
                        dgmain.CurrentCell = dgmain.Rows(index).Cells(2)
                    End Try

                ElseIf result = MsgBoxResult.Cancel Then

                End If
                dgmain.ContextMenuStrip = ContextMenuStrip2
            Else
                If result = MsgBoxResult.Yes Then
                    subqty_form.ShowDialog()
                    'MsgBox("Releasing Of DJ Done!", vbInformation)
                    cnt = 0
                    save_listing_report()
                    'dgmain.Rows.RemoveAt(index)
                    stat = "Released"
                    UpdateImported()
                    table.Rows.RemoveAt(index)
                    Try
                        index = 0
                        dgmain.CurrentCell = dgmain.Rows(index).Cells(2)
                    Catch ex As Exception

                    End Try
                ElseIf result = MsgBoxResult.No Then

                    dgmain.Rows(index).Cells(9).Value = "Released"
                    datemod = Date.Now.ToShortDateString
                    'declare variable
                    dgmain.Rows(index).Cells(13).Value = datemod
                    datecreate = Date.Now.ToString
                    monthmod = MonthName(Month(dgmain.Rows(index).Cells(13).Value)).ToUpper
                    yearmod = Year(dgmain.Rows(index).Cells(13).Value)
                    djstat = "Released"
                    subqty = dgmain.Rows(index).Cells(6).Value
                    datetimerel = Date.Now.ToString
                    daterel = Date.Now.ToShortDateString
                    'MsgBox("Releasing Of DJ Done!", vbOK + vbInformation, Title:="Relased Done!")
                    dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Red
                    save_listing_report()
                    cnt = 0
                    'dgmain.Rows.RemoveAt(index)
                    stat = "Released"
                    UpdateImported()
                    table.Rows.RemoveAt(index)
                    Try
                        index = 0
                        dgmain.CurrentCell = dgmain.Rows(index).Cells(2)
                    Catch ex As Exception

                    End Try
                ElseIf result = MsgBoxResult.Cancel Then

                End If
                dgmain.ContextMenuStrip = ContextMenuStrip2

            End If
            
        Else
            MsgBox("Before Releasing Pleased MSL If already found!!", vbCritical)
        End If
        index += 1

    End Sub
    Private Sub ClosedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClosedToolStripMenuItem.Click
        stat = "Cancel"
        Dim result As MsgBoxResult = MsgBox("Do You Really Want To Cancel Selected DJ?", vbYesNo + vbQuestion, Title:="Cancel DJ")

        If result = MsgBoxResult.Yes Then
            dgmain.Rows(index).Cells(9).Value = "Cancelled"
            datemod = Date.Now.ToShortDateString
            'declare variable
            dgmain.Rows(index).Cells(13).Value = datemod
            datecreate = Date.Now.ToString
            monthmod = MonthName(Month(dgmain.Rows(index).Cells(13).Value)).ToUpper
            yearmod = Year(dgmain.Rows(index).Cells(13).Value)
            djstat = "Cancelled"
            subqty = dgmain.Rows(index).Cells(6).Value
            datetimerel = Date.Now.ToString
            daterel = Date.Now.ToShortDateString
            'MsgBox("Releasing Of DJ Done!", vbOK + vbInformation, Title:="Relased Done!")
            dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Red
            cnt = 0
            'dgmain.Rows.RemoveAt(index)
            sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID='" & dgmain.Rows(index).Cells(20).Value & "' AND username='" & ssusername.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                update_cancel()
            Else
                save_cancel()
            End If
            'dgmain.Rows.RemoveAt(index)
            UpdateImported()
            table.Rows.RemoveAt(index)
            Try
                index = 0
                dgmain.CurrentCell = dgmain.Rows(index).Cells(2)
            Catch ex As Exception

            End Try
        End If

    End Sub

    Private Sub CompleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CompleteToolStripMenuItem.Click
        stat = "Complete"
        Dim result As MsgBoxResult = MsgBox("Do You Really Want To Complete Selected DJ?", vbYesNo + vbQuestion, Title:="Complete DJ")
        If result = MsgBoxResult.Yes Then
            dgmain.Rows(index).Cells(9).Value = "Cancelled"
            datemod = Date.Now.ToShortDateString
            'declare variable
            dgmain.Rows(index).Cells(13).Value = datemod
            datecreate = Date.Now.ToString
            monthmod = MonthName(Month(dgmain.Rows(index).Cells(13).Value)).ToUpper
            yearmod = Year(dgmain.Rows(index).Cells(13).Value)
            djstat = "Completed"
            subqty = dgmain.Rows(index).Cells(6).Value
            datetimerel = Date.Now.ToString
            daterel = Date.Now.ToShortDateString
            'MsgBox("Releasing Of DJ Done!", vbOK + vbInformation, Title:="Relased Done!")
            dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Red
            cnt = 0
            'dgmain.Rows.RemoveAt(index)
            sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID='" & dgmain.Rows(index).Cells(20).Value & "' AND username='" & ssusername.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                update_cancel()
            Else
                save_cancel()
            End If
            'dgmain.Rows.RemoveAt(index)
            UpdateImported()
            table.Rows.RemoveAt(index)
            Try
                index = 0
                dgmain.CurrentCell = dgmain.Rows(index).Cells(2)
            Catch ex As Exception

            End Try
        End If
    End Sub
    Private Sub ClosedToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ClosedToolStripMenuItem1.Click
        stat = "Close"
        Dim result As MsgBoxResult = MsgBox("Do You Really Want To Close Selected DJ?", vbYesNo + vbQuestion, Title:="Close DJ")
        If result = MsgBoxResult.Yes Then
            dgmain.Rows(index).Cells(9).Value = "Cancelled"
            datemod = Date.Now.ToShortDateString
            'declare variable
            dgmain.Rows(index).Cells(13).Value = datemod
            datecreate = Date.Now.ToString
            monthmod = MonthName(Month(dgmain.Rows(index).Cells(13).Value)).ToUpper
            yearmod = Year(dgmain.Rows(index).Cells(13).Value)
            djstat = "Closed"
            subqty = dgmain.Rows(index).Cells(6).Value
            datetimerel = Date.Now.ToString
            daterel = Date.Now.ToShortDateString
            'MsgBox("Releasing Of DJ Done!", vbOK + vbInformation, Title:="Relased Done!")
            dgmain.Rows(index).DefaultCellStyle.ForeColor = Color.Red
            cnt = 0
            'dgmain.Rows.RemoveAt(index)
            UpdateImported()
            table.Rows.RemoveAt(index)
            sql.executequery("SELECT * FROM LISTING_REPORT_TEST WHERE sessionID='" & dgmain.Rows(index).Cells(20).Value & "' AND username='" & ssusername.Text & "';")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                update_cancel()
            Else
                save_cancel()
            End If
            Try
                index = 0
                dgmain.CurrentCell = dgmain.Rows(index).Cells(2)
            Catch ex As Exception

            End Try
        End If
    End Sub
    Private Sub dgmain_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgmain.CellEnter
        'sql.executequery("UPDATE LISTING_REPORT_TEST SET tla_dj= '" & tladj & "',tla_qty ='" & tlaqty & "' ,start_qty='" & subqty & "', datemodified='" & datemod & "', date='" & datecreate & "',Yearmodified='" & yearmod & "'," & _
        '                  "Monthmodified='" & monthmod & "',status='Released',dateandtimereleased='" & datetimerel & "',datereleased='" & daterel & "',sessionID='released',releasedpopup='For update',unreleasedpopup='For released',verifyloaddj='No',MSLStatus='MSL FOUND' " & _
        '                  "WHERE ID='" & dgmain.Rows(index).Cells(19).Value & "';")
        'If sql.hasexception(True) Then Exit Sub
        'origremarks = dgmain.Rows(index).Cells(10).Value
    End Sub

    Private Sub txtremarks_TextChanged(sender As Object, e As EventArgs) Handles txtremarks.TextChanged

    End Sub


    Private Sub tsdjcomplet_Click(sender As Object, e As EventArgs) Handles tsdjcomplet.Click
        dj_cancel_complete_form.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' SearchCellValue()
    End Sub

    'Private Sub SearchCellValue()
    '    Try
    '        For Each row As DataGridViewRow In dgmain.Rows
    '            For Each cell As DataGridViewCell In row.Cells
    '                If cell.Value IsNot DBNull.Value And cell.Value IsNot Nothing Then 'you also need to check for the "Nothing" value
    '                    If cell.Value.ToString().Equals(txtsearch.Text) Then
    '                        dgmain.MultiSelect = False
    '                        dgmain.SelectionMode = DataGridViewSelectionMode.CellSelect 'add this to only select a cell, not the entire row
    '                        cell.Selected = True
    '                        MsgBox("Data Found!!", vbInformation)
    '                        Exit Sub
    '                    End If

    '                End If
    '            Next
    '        Next
    '    Catch ex As Exception

    '    End Try

    'End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        bs.Filter = "MODEL Like '%" & txts.Text & "%'"
        dgmain.DataSource = bs

        'TryCast(dgmain.DataSource, DataTable).DefaultView.RowFilter = _
        '    String.Format("model_name like '%" & txts.Text & "%'")
        'Dim tab As DataTable = DirectCast(dgmain.DataSource, DataTable)

        'Dim dv As DataView
        'dv = New DataView(tab, "type = 'business' ", "type Desc", DataViewRowState.CurrentRows)
        'dgmain.DataSource = dv

        'Dim dt As DataTable
        'dt.DefaultView.RowFilter = "id_name='" & txts.Text & "'"
        'dgmain.DataSource = dt

    End Sub

    Private Sub txts_TextChanged(sender As Object, e As EventArgs) Handles txts.TextChanged

    End Sub

    Private Sub tslexport_Click(sender As Object, e As EventArgs) Handles tslexport.Click

    End Sub
End Class