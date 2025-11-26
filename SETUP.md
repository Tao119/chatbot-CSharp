# CHATBOT AI - セットアップガイド

## 必須設定

### OpenAI API キーの設定

アプリケーションを実行する前に、OpenAI API キーを設定する必要があります。

#### 方法 1: 環境変数（推奨）

`.env`ファイルを作成して、以下の内容を追加：

```
OPENAI_API_KEY=your-api-key-here
```

#### 方法 2: appsettings.json

`src/MedicalChatBot.UI/appsettings.json`を編集：

```json
{
  "LLM": {
    "OpenAI": {
      "ApiKey": "your-api-key-here"
    }
  }
}
```

**重要**: API キーを含むファイルは絶対に Git にコミットしないでください！

## 実行方法

```bash
dotnet run --project src/MedicalChatBot.UI/MedicalChatBot.UI.csproj
```

## テストアカウント

- Email: admin@samplemedical.com
- Password: Admin123!

## 機能

- OpenAI API を使用した医療チャットボット
- 日本語/英語の多言語対応
- チャットルームの作成・管理
- LLM による自動タイトル生成
- ストリーミング応答

## 注意事項

現在はメモリ内でデータを管理しているため、アプリケーションを終了するとチャット履歴は消えます。
