# Passgen

Windows向けのシンプルなパスワード生成アプリです。WPFで作られており、.NET 10を使用します。

## Windowsにインストール・更新する

プロジェクトは `C:\Users\butch\passgen` にあります。Windows側にmiseをインストールし、PowerShellでプロジェクトフォルダーへ移動してください。

```powershell
cd "$env:USERPROFILE\passgen"
```

プロジェクトのmise設定に.NET 10 SDKが定義されています。初回は次を実行します。

```powershell
mise install
```

アプリは自己完結型で発行するため、利用するPCには.NETの追加インストールは不要です。

初回インストール時も更新時も、Passgenを終了してから次のmiseタスクを実行します。Windows x64向けに自己完結型のEXEを発行し、`%LOCALAPPDATA%\Programs\Passgen` を作成してから配置します。

```powershell
mise run deploy
```

インストール先は `%LOCALAPPDATA%\Programs\Passgen\Passgen.exe` です。プロジェクトを別の場所に置いている場合は、PowerShellでの移動先をその場所に変更してください。
