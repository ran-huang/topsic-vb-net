# TOPSIC-VB-NET

TOPSIC解答をまとめるところ。

> 以下の手順は **Mac 環境** を前提にしています（Windows ではありません）。

## セットアップ

- .NET SDK (net10.0) がインストールされていること
- VS Code + C# 拡張機能（デバッグに使用）

## 新しい問題を追加する

1. 雛形を生成する

    ```
    scripts/new_problem.sh <ModuleName> "問題タイトル"
    ```

    例:

    ```
    scripts/new_problem.sh abc233_b "A Reverse"
    ```

    `topsic/Solutions/abc233_b.vb` が生成される（`Module abc233_b` + `Public Sub Run()` の雛形）。

    `ModuleName` は正しい VB 識別子にすること（英字始まり、英数字とアンダースコアのみ）。

2. `Run()` の中に解答コードを書く（`Console.ReadLine()` / `Console.WriteLine()` で入出力）

3. ローカルで動作確認する

    ```
    dotnet run --project topsic -- abc233_b
    ```
    または VS Code で F5 を押し、`abc233_b` を入力する。

4. TOPSIC に提出する

    `Run()` の中身をコピーして、次の形にして提出する。

    ```vb
    Module Main
        Sub Main(args As String())
            ' ここに Run() の中身を貼り付ける
        End Sub
    End Module
    ```

5. git にコミットする

    ```
    git add topsic/Solutions/abc233_b.vb
    git commit -m "add abc233_b"
    git push
    ```
