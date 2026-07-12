Imports System

''' <summary>
''' 题目：A Reverse
''' 本地调试： dotnet run --project topsic -- abc233_b
''' 提交 TOPSIC 时：把下面 Run() 的方法体复制进 Module Main 的 Sub Main() 里。
''' </summary>
Module abc233_b
    Public Sub Run()
        '入力値を取得
        Dim input() as String = Console.ReadLine().Split(" ")
        Dim L as Integer = Integer.Parse(input(0))
        Dim R as Integer = Integer.Parse(input(1))
        Dim str as String = Console.ReadLine()

        '文字列を反転させる
        Dim reversedStr as String = str.Substring(0, L-1) & StrReverse(str.Substring(L-1, R-L+1)) & str.Substring(R)

        '出力
        Console.WriteLine(reversedStr)
    End Sub
End Module
