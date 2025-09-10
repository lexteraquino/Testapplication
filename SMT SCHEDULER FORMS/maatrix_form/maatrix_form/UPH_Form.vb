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

Public Class UPH_Form
    Public sql As New dataclass

    Sub data_load()
        sql.executequery("SELECT A.MODEL,A.ORACLE_ASSY,A.BRD_TYPE,A.PROCESS,A.ORACLE_PCB_PART_NO,A.AI_SMT,B.UPH,C.LINE,A.PASTE_GLUE,A.SEQUENCE,A.PANEL_BRD,A.LCM" & _
                         " FROM MATRIX as A INNER JOIN MACHINE_ALLOCATION as B ON  A.NO_CODE = B.ID_CODE" & _
                         " INNER JOIN LINE_TYPE as C ON B.ID_LINE=C.ID_LINE ORDER BY A.MODEL")
        If sql.hasexception(True) Then Exit Sub
        dgmain.DataSource = sql.dbdt
    End Sub

    Sub Load_per_cat()
        If cbsearchopt.SelectedIndex = 0 Then
            sql.executequery("SELECT A.MODEL,A.ORACLE_ASSY,A.BRD_TYPE,A.PROCESS,A.ORACLE_PCB_PART_NO,A.AI_SMT,B.UPH,C.LINE,A.PASTE_GLUE,A.SEQUENCE,A.PANEL_BRD,A.LCM" & _
                       " FROM MATRIX as A INNER JOIN MACHINE_ALLOCATION as B ON  A.NO_CODE = B.ID_CODE" & _
                       " INNER JOIN LINE_TYPE as C ON B.ID_LINE=C.ID_LINE" & _
                       " WHERE B.MODEL = '" & cbseacrh.Text & "' ORDER BY A.MODEL;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                dgmain.DataSource = sql.dbdt
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If
        ElseIf cbsearchopt.SelectedIndex = 1 Then
            sql.executequery("SELECT A.MODEL,A.ORACLE_ASSY,A.BRD_TYPE,A.PROCESS,A.ORACLE_PCB_PART_NO,A.AI_SMT,B.UPH,C.LINE,A.PASTE_GLUE,A.SEQUENCE,A.PANEL_BRD,A.LCM" & _
                       " FROM MATRIX as A INNER JOIN MACHINE_ALLOCATION as B ON  A.NO_CODE = B.ID_CODE" & _
                       " INNER JOIN LINE_TYPE as C ON B.ID_LINE=C.ID_LINE" & _
                       " WHERE A.ORACLE_ASSY = '" & cbseacrh.Text & "' ORDER BY A.MODEL;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                dgmain.DataSource = sql.dbdt
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If
        ElseIf cbsearchopt.SelectedIndex = 2 Then
            sql.executequery("SELECT A.MODEL,A.ORACLE_ASSY,A.BRD_TYPE,A.PROCESS,A.ORACLE_PCB_PART_NO,A.AI_SMT,B.UPH,C.LINE,A.PASTE_GLUE,A.SEQUENCE,A.PANEL_BRD,A.LCM" & _
                       " FROM MATRIX as A INNER JOIN MACHINE_ALLOCATION as B ON  A.NO_CODE = B.ID_CODE" & _
                       " INNER JOIN LINE_TYPE as C ON B.ID_LINE=C.ID_LINE" & _
                       " WHERE C.LINE = '" & cbseacrh.Text & "' ORDER BY A.MODEL;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                dgmain.DataSource = sql.dbdt
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If
        ElseIf cbsearchopt.SelectedIndex = 3 Then
            sql.executequery("SELECT A.MODEL,A.ORACLE_ASSY,A.BRD_TYPE,A.PROCESS,A.ORACLE_PCB_PART_NO,A.AI_SMT,B.UPH,C.LINE,A.PASTE_GLUE,A.SEQUENCE,A.PANEL_BRD,A.LCM" & _
                       " FROM MATRIX as A INNER JOIN MACHINE_ALLOCATION as B ON  A.NO_CODE = B.ID_CODE" & _
                       " INNER JOIN LINE_TYPE as C ON B.ID_LINE=C.ID_LINE" & _
                       " WHERE C.MACHINE = '" & cbseacrh.Text & "' ORDER BY A.MODEL;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                dgmain.DataSource = sql.dbdt
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If
        ElseIf cbsearchopt.SelectedIndex = 4 Then
            sql.executequery("SELECT A.MODEL,A.ORACLE_ASSY,A.BRD_TYPE,A.PROCESS,A.ORACLE_PCB_PART_NO,A.AI_SMT,B.UPH,C.LINE,A.PASTE_GLUE,A.SEQUENCE,A.PANEL_BRD,A.LCM" & _
                       " FROM MATRIX as A INNER JOIN MACHINE_ALLOCATION as B ON  A.NO_CODE = B.ID_CODE" & _
                       " INNER JOIN LINE_TYPE as C ON B.ID_LINE=C.ID_LINE" & _
                       " WHERE C.LOCATION = '" & cbseacrh.Text & "' ORDER BY A.MODEL;")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                dgmain.DataSource = sql.dbdt
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If

        End If

    End Sub

    Private Sub UPH_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        data_load()
    End Sub

    Private Sub cbsearchopt_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbsearchopt.SelectedIndexChanged
        dgmain.Cursor = Cursors.AppStarting
        dgmain.DataSource = ""
        cbseacrh.Visible = True
        lblstatus.Text = "Loading Data ......."
        cbseacrh.SelectedIndex = -1
        cbseacrh.Items.Clear()
        If cbsearchopt.SelectedIndex = 0 Then
            sql.executequery("SELECT DISTINCT MODEL FROM MACHINE_ALLOCATION WHERE MODEL IS NOT NULL Order by MODEL")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctr As DataRow In sql.dbdt.Rows
                    cbseacrh.Items.Add(ctr("MODEL"))
                Next
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If
        ElseIf cbsearchopt.SelectedIndex = 1 Then
            sql.executequery("SELECT DISTINCT ORACLE_ASSY FROM MATRIX WHERE ORACLE_ASSY IS NOT NULL Order by ORACLE_ASSY")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctr As DataRow In sql.dbdt.Rows
                    cbseacrh.Items.Add(ctr("ORACLE_ASSY"))
                Next
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If
        ElseIf cbsearchopt.SelectedIndex = 2 Then
            sql.executequery("SELECT DISTINCT LINE FROM LINE_TYPE WHERE LINE IS NOT NULL Order by LINE")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctr As DataRow In sql.dbdt.Rows
                    cbseacrh.Items.Add(ctr("LINE"))
                Next
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If
        ElseIf cbsearchopt.SelectedIndex = 3 Then
            sql.executequery("SELECT DISTINCT MACHINE FROM LINE_TYPE WHERE MACHINE IS NOT NULL Order by MACHINE")
            If sql.hasexception(True) Then Exit Sub
            If sql.recordcount > 0 Then
                For Each ctr As DataRow In sql.dbdt.Rows
                    cbseacrh.Items.Add(ctr("MACHINE"))
                Next
            Else
                MsgBox("No Data to Filter", vbInformation, "MODEL")
            End If
        ElseIf cbsearchopt.SelectedIndex = 4 Then
            cbseacrh.Items.Add("CAVITE")
            cbseacrh.Items.Add("LAGUNA")
        ElseIf cbsearchopt.SelectedIndex = 5 Then
            data_load()
            cbseacrh.Visible = False
        End If
        lblstatus.Text = ""
        dgmain.Cursor = Cursors.Hand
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

    Private Sub cbseacrh_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbseacrh.SelectedIndexChanged
        If cbseacrh.SelectedIndex > -1 Then
            dgmain.Cursor = Cursors.AppStarting
            dgmain.DataSource = ""
            lblstatus.Text = "Loading Data ....."
            Load_per_cat()
            lblstatus.Text = ""
            dgmain.Cursor = Cursors.Hand
        End If

    End Sub
    Private Sub SaveGridToExcel()
        'Dim DGV As New DataGridView
        Dim formatrange As Excel.Range

        Dim dates As Date = Date.Now
        Dim dateconv As String = Format(dates, "MM-dd-yyyy")
        If dgmain.Rows.Count > 0 Then
            Dim filename As String = "MACHINE ALLOCATION as Of " & dateconv
            Dim SV As SaveFileDialog = New SaveFileDialog()
            SV.FileName = filename
            SV.Filter = "EXCEL FILES|*.xlsx;*.xls"
            Dim result As DialogResult = SV.ShowDialog()

            If result = DialogResult.OK Then
                dgmain.Cursor = Cursors.AppStarting
                'tslexport.Text = "EXPORTING....."

                filename = SV.FileName
                Dim multiselect As Boolean = dgmain.MultiSelect
                dgmain.MultiSelect = True
                dgmain.SelectAll()
                dgmain.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText
                Clipboard.SetDataObject(dgmain.GetClipboardContent())
                Dim results = System.Convert.ToString(Clipboard.GetData(DataFormats.Text))
                dgmain.ClearSelection()
                dgmain.MultiSelect = multiselect
                Dim XCELAPP As Microsoft.Office.Interop.Excel.Application = Nothing
                Dim XWORKBOOK As Microsoft.Office.Interop.Excel.Workbook = Nothing
                Dim XSHEET As Microsoft.Office.Interop.Excel.Worksheet = Nothing
                Dim misValue As Object = System.Reflection.Missing.Value
                XCELAPP = New Excel.Application()
                XWORKBOOK = XCELAPP.Workbooks.Add(misValue)
                'XSHEET.Columns.Width = 20

                XCELAPP.DisplayAlerts = False
                XCELAPP.Visible = False
                XSHEET = XWORKBOOK.ActiveSheet
                XSHEET.Paste()
                'formatting 
                For x As Integer = 1 To 12
                    formatrange = XSHEET.Columns(x)
                    formatrange.ColumnWidth = 20
                Next

                'xlrange = xlwrksheet.Range("A1:AF1", misValue)
                formatrange = XSHEET.Range("A1:L1", misValue)
                formatrange.Interior.Color = Color.Black
                formatrange.Font.Bold = True
                formatrange.Font.Color = Color.White
                'xlrange.Interior.Color = Color.Black
                'xlrange.Font.Bold = True
                'xlrange.Font.Color = Color.White
                'formatrange = XSHEET.Rows(1)
                'formatrange.Font.Background = Color.Blue

                XWORKBOOK.SaveAs(filename, Excel.XlFileFormat.xlOpenXMLWorkbook)
                XWORKBOOK.Close(False)
                XCELAPP.Quit()

                MsgBox("Exporting Done!", MsgBoxStyle.Information, Title:="Export")
                Process.Start(SV.FileName)

                Try
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(XSHEET)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(XWORKBOOK)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(XCELAPP)
                Catch
                End Try
            End If
        End If
    End Sub
    Private Sub ExportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToolStripMenuItem.Click
        'ExportData()
        If dgmain.Rows.Count > 0 Then
            lblstatus.Text = "Exporting...."
            SaveGridToExcel()
            lblstatus.Text = ""
        Else
            MsgBox("No Data to Export", vbCritical, "EXPORT")
        End If
       
    End Sub
End Class