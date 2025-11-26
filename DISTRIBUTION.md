# CHATBOT AI - 配布ガイド

## 配布パッケージ

以下のプラットフォーム用のパッケージが用意されています：

- `CHATBOT-AI-macOS-arm64.tar.gz` (54MB) - macOS Apple Silicon (M1/M2/M3)
- `CHATBOT-AI-macOS-x64.tar.gz` (55MB) - macOS Intel
- `CHATBOT-AI-Windows-x64.tar.gz` (53MB) - Windows 10/11 (64bit)
- `CHATBOT-AI-Linux-x64.tar.gz` (51MB) - Linux (64bit)

## 配布方法

### 1. GitHub Releases（推奨）

1. GitHub リポジトリで新しい Release を作成
2. タグ名: `v1.0.0`
3. リリースタイトル: `CHATBOT AI v1.0.0`
4. 4 つのアーカイブファイルをアップロード
5. リリースノートを記載

### 2. ファイル共有サービス

- Google Drive
- Dropbox
- OneDrive
- WeTransfer

### 3. 自社サーバー

- Web サーバーにアップロードしてダウンロードリンクを提供

## ユーザー向けインストール手順

### macOS

1. アーカイブをダウンロード（Apple Silicon: arm64、Intel: x64）
2. ダブルクリックで解凍
3. フォルダ内の`appsettings.json.example`を`appsettings.json`にコピー
4. `appsettings.json`を編集して OpenAI API キーを設定
5. ターミナルで実行:
   ```bash
   cd osx-arm64  # または osx-x64
   ./MedicalChatBot.UI
   ```

初回実行時にセキュリティ警告が出る場合:

```bash
xattr -cr MedicalChatBot.UI
```

### Windows

1. アーカイブをダウンロード
2. 解凍ツール（7-Zip、WinRAR など）で解凍
3. フォルダ内の`appsettings.json.example`を`appsettings.json`にコピー
4. `appsettings.json`を編集して OpenAI API キーを設定
5. `MedicalChatBot.UI.exe`をダブルクリックで実行

### Linux

1. アーカイブをダウンロード
2. ターミナルで解凍:
   ```bash
   tar -xzf CHATBOT-AI-Linux-x64.tar.gz
   cd linux-x64
   ```
3. `appsettings.json.example`を`appsettings.json`にコピー
4. `appsettings.json`を編集して OpenAI API キーを設定
5. 実行権限を付与して実行:
   ```bash
   chmod +x MedicalChatBot.UI
   ./MedicalChatBot.UI
   ```

## 必須要件

- OpenAI API キー（https://platform.openai.com/api-keys で取得）
- インターネット接続

## テストアカウント

- Email: `admin@samplemedical.com`
- Password: `Admin123!`

## サポート

問題が発生した場合は、GitHub の Issues ページで報告してください。

## セキュリティ注意事項

- API キーは絶対に他人と共有しないでください
- appsettings.json ファイルは安全な場所に保管してください
- 本番環境では、環境変数を使用して API キーを管理することを推奨します
