
Imports System.Security.Cryptography
Module encrypting

    Private tripledes As New TripleDESCryptoServiceProvider

    Public Function encode(ByVal plaintext As String) As String
        Dim plaintextbytes() As Byte = System.Text.Encoding.Unicode.GetBytes(plaintext)
        Dim ms As New System.IO.MemoryStream
        Dim encstream As New CryptoStream(ms, tripledes.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write)
        encstream.Write(plaintextbytes, 0, plaintextbytes.Length)
        encstream.FlushFinalBlock()
        Return Convert.ToBase64String(ms.ToArray)
    End Function
    Public Function decode(ByVal encryptedtext As String) As String
        Dim encryptedbytes() As Byte = Convert.FromBase64String(encryptedtext)
        Dim ms As New System.IO.MemoryStream
        Dim decstream As New CryptoStream(ms, tripledes.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write)
        decstream.Write(encryptedbytes, 0, encryptedbytes.Length)
        decstream.FlushFinalBlock()
        Return System.Text.Encoding.Unicode.GetString(ms.ToArray)
    End Function

End Module
