# Passgen

Windows向けのシンプルなパスワード生成アプリです。WPFで作られており、.NET 10を使用します。

## Windowsでビルド・更新する

プロジェクトは `C:\Users\butch\passgen` にあります。Windows側にmiseをインストールし、PowerShellでプロジェクトフォルダーへ移動してください。

```powershell
cd "$env:USERPROFILE\passgen"
```

プロジェクトのmise設定に.NET 10 SDKが定義されています。初回は次を実行します。

```powershell
mise install
```

アプリは自己完結型で発行するため、利用するPCには.NETの追加インストールは不要です。

更新する場合は、Passgenを終了してから次のmiseタスクを実行します。Windows x64向けに発行し、インストール済みEXEを上書きします。

```powershell
mise run update
```

プロジェクトを別の場所に置いている場合は、PowerShellでの移動先をその場所に変更してください。
