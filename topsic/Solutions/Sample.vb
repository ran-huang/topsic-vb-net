Imports System

''' <summary>
''' 示例题解：读入一个整数 N，输出 N * 2。
''' 本地调试： dotnet run --project topsic -- Sample
''' 提交 TOPSIC 时：把下面 Run() 的方法体复制进 Module Main 的 Sub Main() 里。
''' </summary>
Module Sample
    Public Sub Run()
        Dim n As Integer = Integer.Parse(Console.ReadLine())
        Console.WriteLine(n * 2)
    End Sub
End Module
