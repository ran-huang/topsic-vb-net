Imports System
Imports System.Linq
Imports System.Reflection

''' <summary>
''' 本地调试用的公共入口。各题解写在 Solutions/ 下的独立 Module 里，
''' 提供一个 Public Shared Sub Run()，本 Main 通过反射按名字调度。
''' 提交 TOPSIC 时，把对应 Run() 的方法体复制进 Module Main / Sub Main 即可。
''' </summary>
Module Program
    Sub Main(args As String())
        If args.Length = 0 Then
            Console.WriteLine("Usage: dotnet run -- <ProblemId>")
            Console.WriteLine()
            Console.WriteLine("Available problems:")
            For Each name In GetProblemNames()
                Console.WriteLine("  " & name)
            Next
            Return
        End If

        Dim problemId = args(0)
        Dim runMethod = FindRunMethod(problemId)

        If runMethod Is Nothing Then
            Console.Error.WriteLine($"Problem '{problemId}' not found.")
            Environment.Exit(1)
            Return
        End If

        runMethod.Invoke(Nothing, Nothing)
    End Sub

    Private Function FindRunMethod(problemId As String) As MethodInfo
        Return Assembly.GetExecutingAssembly().GetTypes().
            Where(Function(t) t.Name.Equals(problemId, StringComparison.OrdinalIgnoreCase)).
            Select(Function(t) t.GetMethod("Run", BindingFlags.Public Or BindingFlags.Static)).
            FirstOrDefault(Function(m) m IsNot Nothing)
    End Function

    Private Function GetProblemNames() As IEnumerable(Of String)
        Return Assembly.GetExecutingAssembly().GetTypes().
            Where(Function(t) t.Name <> "Program" AndAlso t.GetMethod("Run", BindingFlags.Public Or BindingFlags.Static) IsNot Nothing).
            Select(Function(t) t.Name).
            OrderBy(Function(n) n)
    End Function
End Module
