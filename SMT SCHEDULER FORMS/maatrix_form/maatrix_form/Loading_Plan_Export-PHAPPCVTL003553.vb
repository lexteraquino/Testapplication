
Imports System.Linq
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports Microsoft.Office.Core
Imports Excel = Microsoft.Office.Interop.Excel
Imports ExcelAutoFormat = Microsoft.Office.Interop.Excel.XlRangeAutoFormat
Imports Microsoft.Office.Interop
Imports System.IO
Imports System.Xml.XPath
Imports System.Data
Imports System.Xml
Public Class Loading_Plan_Export
    Public sql As New dataclass
    Public lineval As String
    Dim perce As Integer
    Dim cvline1 As String
    Dim cvline2 As String
    Dim cvline3 As String
    Dim cvline4 As String
    Dim cvline5 As String
    Dim cvaxial1 As String
    Dim cvaxial2 As String
    Dim cvradial1 As String
    Dim cvradial2 As String
    Dim cvsequencer As String

    Dim lgline1 As String
    Dim lgline2 As String
    Dim lgline3 As String
    Dim lgline4 As String
    Dim lgline5 As String
    Dim lgline5A As String
    Dim lgline6 As String
    Dim lgline7 As String
    Dim lgline8 As String
    Dim lgaxial1 As String
    Dim lgradial1 As String


    Private Sub SelectLine()
        If cblgaxial1.Checked = True Then
            lineval = "LG-AXIAL_1"
            ExportLine()
        End If
        If cblgradial1.Checked = True Then
            lineval = "LG-RADIAL_1"
            ExportLine()
        End If

        If cblgbaseplate.Checked = True Then
            lineval = "LG-BASEPLATE"
            ExportLine()
        End If

        If cblgline1.Checked = True Then
            lineval = "LG-LINE_1"
            ExportLine()
        End If

        If cblgline2.Checked = True Then
            lineval = "LG-LINE_2"
            ExportLine()
        End If

        If cblgline3.Checked = True Then
            lineval = "LG-LINE_3"
            ExportLine()
        End If

        If cblgline4.Checked = True Then
            lineval = "LG-LINE_4"
            ExportLine()
        End If

        If cblgline5.Checked = True Then
            lineval = "LG-LINE_5"
            ExportLine()
        End If

        If cblgline5A.Checked = True Then
            lineval = "LG-LINE_5A"
            ExportLine()
        End If

        If cblgline6.Checked = True Then
            lineval = "LG-LINE_6"
            ExportLine()
        End If


        If cblgline7.Checked = True Then
            lineval = "LG-LINE_7"
            ExportLine()
        End If

        If cblgline8.Checked = True Then
            lineval = "LG-LINE_8"
            ExportLine()
        End If

        If cbcaviteaxial1.Checked = True Then
            lineval = "CV-AXIAL_1"
            ExportLine()
        End If
        If cbcaviteaxial2.Checked = True Then
            lineval = "CV-AXIAL_2"
            ExportLine()
        End If
        If cbcaviteline1.Checked = True Then
            lineval = "CV-LINE_1"
            ExportLine()
        End If
        If cbcaviteline2.Checked = True Then
            lineval = "CV-LINE_2"
            ExportLine()
        End If
        If cbcaviteline3.Checked = True Then
            lineval = "CV-LINE_3"
            ExportLine()
        End If

        If cbcaviteline4.Checked = True Then
            lineval = "CV-LINE_4"
            ExportLine()
        End If

        If cbcaviteline5.Checked = True Then
            lineval = "CV-LINE_5"
            ExportLine()
        End If

        If cbcaviteradial1.Checked = True Then
            lineval = "CV-RADIAL_1"
            ExportLine()
        End If

        If cbcaviteradial2.Checked = True Then
            lineval = "CV-RADIAL_2"
            ExportLine()
        End If

        If cbcavitesequencer.Checked = True Then
            lineval = "CV-SEQUENCER"
            ExportLine()
        End If

    End Sub

    Private Sub ExportLine()
        sql.executequery("Select * FROM LOADING_PLAN_TEST WHERE HRS1='1' AND LINE='" & lineval & "' ORDER BY SEQNO ASC;")
        If sql.hasexception(True) Then Exit Sub
        If sql.recordcount > 0 Then
            For Each ctrplan As DataRow In sql.dbdt.Rows
                dgmain.Rows.Add(ctrplan("LINE"), ctrplan("SEQNO"), ctrplan("MAINLINENEEDDATE"), ctrplan("RUNDATE"), ctrplan("MODEL"), ctrplan("SUBASSY"), ctrplan("BRD_TYPE"), ctrplan("ORACLE_PCB_PART_NO"), ctrplan("tla_dj"), ctrplan("dj_no"), _
                                ctrplan("PASTE_GLUE"), ctrplan("sub_qty"), ctrplan("WIPBALANCE"), ctrplan("QTYTORUN"), ctrplan("MATERIALSTATUS"), ctrplan("PROCESS"), ctrplan("UPH"), ctrplan("NOC"), ctrplan("COC"), ctrplan("HRS"), _
                                ctrplan("TTLHRS"), ctrplan("FROM"), ctrplan("TO"), ctrplan("REMARKS"), ctrplan("MPROCAT"), ctrplan("MCupdate1"), ctrplan("MCupdate4"), ctrplan("MCupdate5"), ctrplan("pcbupdate"), ctrplan("NOOFAGING"), ctrplan("set_up_status"), ctrplan("CPH"))
            Next
        End If
    End Sub

    Private Sub Loading_Plan_Export_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgmain.Rows.Clear()
    End Sub

    Private Sub btnexport_Click(sender As Object, e As EventArgs) Handles btnexport.Click
        dgmain.Rows.Clear()
        SelectLine()
        If dgmain.Rows.Count > 0 Then
            ExportData()
        Else
            MsgBox("No Data To Export!", MsgBoxStyle.Exclamation, Title:="EXPORT")
        End If
    End Sub

    Private Sub ExportData()
        Dim dates As Date = Date.Now
        Dim datenow As String
        Dim xlapp As Excel.Application
        Dim xlwrkbook As Excel.Workbook
        Dim xlwrksheet As Excel.Worksheet
        Dim xlrange As Excel.Range
        Dim xlborder As Excel.Border
        Dim misvalue As Object = System.Reflection.Missing.Value
        datenow = Format(dates, "MM_dd_yyyy")
        Dim filename As String = "LOADING_PLAN" & "_" & datenow
        Dim formatrange As Excel.Range
        Dim cnt As Integer

        Dim SV As SaveFileDialog = New SaveFileDialog()
        SV.FileName = filename
        SV.Filter = "EXCEL FILES|*.xlsx;*.xls"
        Dim result As DialogResult = SV.ShowDialog()
        Dim record As Integer
        Try

            If result = DialogResult.OK Then


                'lblpercent.Visible = True
                lblexport.Visible = True
                lblexport.Text = "Loading Record..........."
                lblpercent.Visible = True
                lblpercent.Text = 0
                'Timer1.Start()
                If My.Computer.FileSystem.FileExists(SV.FileName) Then
                    My.Computer.FileSystem.DeleteFile(SV.FileName)
                End If
                xlapp = New Excel.Application
                xlwrkbook = xlapp.Workbooks.Add(misvalue)
                xlwrksheet = xlwrkbook.Sheets("Sheet1")
                filename = SV.FileName
                Timer1.Start()
                For i As Integer = 0 To dgmain.Rows.Count - 1
                    cnt += 1
                    For j As Integer = 0 To dgmain.ColumnCount - 1

                        'xlwrksheet.Cells(1, j + 1) = dgmain.Columns(j).HeaderText.ToString
                        xlwrksheet.Cells(i + 1, j + 1) = dgmain(j, i).Value.ToString

                        lblpercent.Text = cnt

                        'record = i
                    Next
                    'perce += 1
                    'lblpercent.Text = perce
                Next

                'FORMATS

                'For t As Integer = 1 To 2
                '    formatrange = xlwrksheet.Columns(1)
                '    formatrange.Delete()
                'Next
                formatrange = xlwrksheet.Rows(1)
                formatrange.Insert()
                ' rows value
                formatrange = xlwrksheet.Cells(1, 1)
                formatrange.Value = "LINE"
                formatrange = xlwrksheet.Cells(1, 2)
                formatrange.Value = "Seq No."
                formatrange = xlwrksheet.Cells(1, 3)
                formatrange.Value = "ML/DB NEED DATE"
                formatrange = xlwrksheet.Cells(1, 4)
                formatrange.Value = "Run Date"
                formatrange = xlwrksheet.Cells(1, 5)
                formatrange.Value = "Model"
                formatrange = xlwrksheet.Cells(1, 6)
                formatrange.Value = "Assy Level"
                formatrange = xlwrksheet.Cells(1, 7)
                formatrange.Value = "Assy Type"
                formatrange = xlwrksheet.Cells(1, 8)
                formatrange.Value = "PCB PartNumber"
                formatrange = xlwrksheet.Cells(1, 9)
                formatrange.Value = "Main DJ No."
                formatrange = xlwrksheet.Cells(1, 10)
                formatrange.Value = "Sub DJ No."
                formatrange = xlwrksheet.Cells(1, 11)
                formatrange.Value = "Glue/Paste"
                formatrange = xlwrksheet.Cells(1, 12)
                formatrange.Value = "Job Qty"
                formatrange = xlwrksheet.Cells(1, 13)
                formatrange.Value = "Wip Bal"
                formatrange = xlwrksheet.Cells(1, 14)
                formatrange.Value = "Qty To Run"
                formatrange = xlwrksheet.Cells(1, 15)
                formatrange.Value = "Material Status"
                formatrange = xlwrksheet.Cells(1, 16)
                formatrange.Value = "PROCESS"
                formatrange = xlwrksheet.Cells(1, 17)
                formatrange.Value = "UPH"
                formatrange = xlwrksheet.Cells(1, 18)
                formatrange.Value = "NOC"
                formatrange = xlwrksheet.Cells(1, 19)
                formatrange.Value = "COC"
                formatrange = xlwrksheet.Cells(1, 20)
                formatrange.Value = "HRS"
                formatrange = xlwrksheet.Cells(1, 21)
                formatrange.Value = "TTLHRS"
                formatrange = xlwrksheet.Cells(1, 22)
                formatrange.Value = "FROM"
                formatrange = xlwrksheet.Cells(1, 23)
                formatrange.Value = "TO"
                formatrange = xlwrksheet.Cells(1, 24)
                formatrange.Value = "PPC REMARKS"
                formatrange = xlwrksheet.Cells(1, 25)
                formatrange.Value = "PRODUCT TYPE"
                formatrange = xlwrksheet.Cells(1, 26)
                formatrange.Value = "KITTING STATUS NAME/DATE/TIME"
                formatrange = xlwrksheet.Cells(1, 27)
                formatrange.Value = "E TRACE/MANL7 STATUS"
                formatrange = xlwrksheet.Cells(1, 28)
                formatrange.Value = "RCVD BY NAME DATE/TIME"
                formatrange = xlwrksheet.Cells(1, 29)
                formatrange.Value = "PCB UPDATE"
                formatrange = xlwrksheet.Cells(1, 30)
                formatrange.Value = "No Of Aging DJ"
                formatrange = xlwrksheet.Cells(1, 31)
                formatrange.Value = "Set UP STATUS"
                formatrange = xlwrksheet.Cells(1, 32)
                formatrange.Value = "CPH"
                ''formatrange = xlwrksheet.Range(record, 13)
                ''formatrange = xlwrksheet.Columns(33)
                ''formatrange.Delete()
                ''formatrange = xlwrksheet.Columns(34)
                ''formatrange.Delete()
                ''formatrange = xlwrksheet.Columns(14)
                ''formatrange.Delete()

                xlrange = xlwrksheet.Range("A1:AF1", misvalue)
                xlrange.Interior.Color = Color.Black
                xlrange.Font.Bold = True
                xlrange.Font.Color = Color.White

                'For ctr As Integer = 1 To 31
                '    formatrange = xlwrksheet.Cells(1, ctr)
                '    formatrange.Font.Bold = True
                '    formatrange.Font.Color = Color.White
                '    formatrange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black)
                'Next


                xlwrksheet.SaveAs(filename)
                'xlwrkbook.Open()
                xlwrkbook.Close()
                xlapp.Quit()

                releasedobject(xlapp)
                releasedobject(xlwrksheet)
                releasedobject(xlwrkbook)



                MsgBox("SUCCESSFULLY IMPORTED", vbInformation)
                lblpercent.Visible = False
                lblexport.Text = "Opening..........."
                lblpercent.Visible = False
                cnt = 0
                Process.Start(SV.FileName)
                lblexport.Visible = False


            End If
        Catch ex As Exception
            MessageBox.Show("Failed to save !!!", ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error)

            Return
        End Try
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

    Private Sub cballlaguna_CheckedChanged(sender As Object, e As EventArgs) Handles cballlaguna.CheckedChanged
        If cballlaguna.Checked = True Then
            cblgaxial1.Checked = True
            cblgbaseplate.Checked = True
            cblgline1.Checked = True
            cblgline2.Checked = True
            cblgline3.Checked = True
            cblgline4.Checked = True
            cblgline5.Checked = True
            cblgline5A.Checked = True
            cblgline6.Checked = True
            cblgline7.Checked = True
            cblgline8.Checked = True
            cblgradial1.Checked = True

        ElseIf cballlaguna.Checked = False Then
            cblgaxial1.Checked = False
            cblgbaseplate.Checked = False
            cblgline1.Checked = False
            cblgline2.Checked = False
            cblgline3.Checked = False
            cblgline4.Checked = False
            cblgline5.Checked = False
            cblgline5A.Checked = False
            cblgline6.Checked = False
            cblgline7.Checked = False
            cblgline8.Checked = False
            cblgradial1.Checked = False
        End If
    End Sub

    Private Sub cballcavite_CheckedChanged(sender As Object, e As EventArgs) Handles cballcavite.CheckedChanged
        If cballcavite.Checked = True Then
            cbcaviteaxial1.Checked = True
            cbcaviteaxial2.Checked = True
            cbcaviteline1.Checked = True
            cbcaviteline2.Checked = True
            cbcaviteline3.Checked = True
            cbcaviteline4.Checked = True
            cbcaviteline5.Checked = True
            cbcaviteradial1.Checked = True
            cbcaviteradial2.Checked = True
            cbcavitesequencer.Checked = True
        ElseIf cballcavite.Checked = False Then
            cbcaviteaxial1.Checked = False
            cbcaviteaxial2.Checked = False
            cbcaviteline1.Checked = False
            cbcaviteline2.Checked = False
            cbcaviteline3.Checked = False
            cbcaviteline4.Checked = False
            cbcaviteline5.Checked = False
            cbcaviteradial1.Checked = False
            cbcaviteradial2.Checked = False
            cbcavitesequencer.Checked = False
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        'perce += 2
        'lblpercent.Text = perce & "%"
        'If perce = 100 Then
        '    Timer1.Stop()
        '    perce = 0
        '    lblpercent.Visible = False
        '    lblpercent.Text = "0"

        'End If
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Close()
        Loading_Plan_Form.Show()
    End Sub
End Class