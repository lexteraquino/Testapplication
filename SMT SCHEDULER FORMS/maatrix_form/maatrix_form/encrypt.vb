Imports System.Security.Cryptography
Public Class encrypt
    Private tripledes As New TripleDESCryptoServiceProvider
    Public Shared Function encode(ByVal toencrypt As String) As String
        Dim tempchar As String = Nothing
        For i As Integer = 1 To toencrypt.Length
            If System.Convert.ToInt32(toencrypt.Chars(i - 1)) < 240 Then
                tempchar = System.Convert.ToString(System.Convert.ToInt32(toencrypt.Chars(i - 1)) + 100)
            End If
            toencrypt = toencrypt.Remove(i - 1, 1).Insert(i - 1, (CChar(ChrW(tempchar))).ToString())
        Next i
        Return toencrypt


    End Function

    Public Shared Function decode(ByVal toencrypt As String) As String
        Dim tempchar As String = Nothing
        For i As Integer = 1 To toencrypt.Length
            If System.Convert.ToInt32(toencrypt.Chars(i - 1)) > 128 Then
                tempchar = System.Convert.ToString(System.Convert.ToInt32(toencrypt.Chars(i - 1)) - 100)
            End If
            toencrypt = toencrypt.Remove(i - 1, 1).Insert(i - 1, (CChar(ChrW(tempchar))).ToString())
        Next i
        Return toencrypt
    End Function

    'Private Function truncatehas(ByVal key As String, ByVal length As Integer) As Byte()
    '    Dim shai1 As New SHA1CryptoServiceProvider

    '    Dim keybytes() As Byte = System.Text.Encoding.Unicode.GetBytes(key)
    '    Dim hash() As Byte = shai1.ComputeHash(keybytes)

    '    ReDim Preserve hash(length - 1)
    '    Return hash

    'End Function

    'Sub New(ByVal key As String)
    '    tripledes.Key = truncatehas(key, tripledes.KeySize \ 8)
    '    tripledes.IV = truncatehas("", tripledes.BlockSize \ 8)

    'End Sub

    'Public Function encode(ByVal plaintext As String) As String
    '    Dim plaintextbytes() As Byte = System.Text.Encoding.Unicode.GetBytes(plaintext)
    '    Dim ms As New System.IO.MemoryStream
    '    Dim encstream As New CryptoStream(ms, tripledes.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write)
    '    encstream.Write(plaintextbytes, 0, plaintextbytes.Length)
    '    encstream.FlushFinalBlock()

    '    Return Convert.ToBase64String(ms.ToArray)
    'End Function

    'Public Function decode(ByVal encryptedtext As String) As String

    '    Dim encryptedbytes() As Byte = Convert.FromBase64String(encryptedtext)
    '    Dim ms As New System.IO.MemoryStream
    '    Dim decstream As New CryptoStream(ms, tripledes.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write)
    '    decstream.Write(encryptedbytes, 0, encryptedbytes.Length)
    '    decstream.FlushFinalBlock()

    '    Return System.Text.Encoding.Unicode.GetString(ms.ToArray)
    'End Function

End Class
