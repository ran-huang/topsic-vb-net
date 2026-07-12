Imports System

''' <summary>
''' 题目：Various distances
''' 本地调试： dotnet run --project topsic -- abc180_b
''' 提交 TOPSIC 时：把下面 Run() 的方法体复制进 Module Main 的 Sub Main() 里。
''' </summary>
Module abc180_b
    Public Sub Run()
        Dim n as Integer = Integer.Parse(Console.ReadLine())
        Dim arr as Integer() = Array.ConvertAll(Console.ReadLine().Split(" "), Function(x) Integer.Parse(x))

        Console.WriteLine(getManhattan(arr))
        Console.WriteLine(getEuclid(arr))
        Console.WriteLine(getChebyshev(arr))
    End Sub

    Function getManhattan(arr as Integer()) as Long
        Dim result as Long = 0
        For i as Integer = 0 to arr.Length - 1
            result += Math.Abs(arr(i))
        Next
        return result
    End Function

    Function getEuclid(arr as Integer()) as Double
        Dim result as Long = 0
        For i as Integer = 0 to arr.Length - 1
            result += Math.Pow(Math.Abs(arr(i)),2)
        Next
        return Math.Sqrt(result)
    End Function

    Function getChebyshev(arr as Integer()) as Long
        Dim result as Long = 0
        For i as Integer = 0 to arr.Length - 1
            If result < Math.Abs(arr(i)) Then
                result = Math.Abs(arr(i))
            End If
        Next
        return result
    End Function

End Module
