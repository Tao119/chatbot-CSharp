# 開発ガイド

## 環境構築（macOS）

### 必要なツール

1. **.NET 9.0 SDK**

   ```bash
   # Homebrewを使用してインストール
   brew install dotnet

   # インストール確認
   dotnet --version
   ```

2. **Git**

   ```bash
   # Homebrewでインストール（通常は既にインストール済み）
   brew install git
   ```

3. **推奨エディタ**
   - Visual Studio Code + C# Dev Kit
   - JetBrains Rider
   - Visual Studio for Mac

### プロジェクトセットアップ

```bash
# リポジトリをクローン
git clone [repository-url]
cd hospitalChatBot

# 依存関係の復元
dotnet restore

# ビルド確認
dotnet build

# 実行確認
dotnet run
```

## ブランチ戦略（Git Flow）

### ブランチ構成

- `main` - 本番環境用の安定版
- `develop` - 開発統合ブランチ
- `feature/*` - 機能開発ブランチ
- `release/*` - リリース準備ブランチ
- `hotfix/*` - 緊急修正ブランチ

### 開発フロー

1. **機能開発**

   ```bash
   # developから新機能ブランチを作成
   git checkout develop
   git pull origin develop
   git checkout -b feature/chat-history-save

   # 開発・コミット
   git add .
   git commit -m "feat: チャット履歴保存機能を追加"

   # プッシュ・プルリクエスト作成
   git push origin feature/chat-history-save
   ```

2. **リリース準備**

   ```bash
   # developからリリースブランチを作成
   git checkout -b release/v1.1.0 develop

   # バージョン更新・最終調整
   # テスト・ドキュメント更新

   # mainとdevelopにマージ
   git checkout main
   git merge --no-ff release/v1.1.0
   git tag v1.1.0

   git checkout develop
   git merge --no-ff release/v1.1.0
   ```

3. **緊急修正**

   ```bash
   # mainから緊急修正ブランチを作成
   git checkout -b hotfix/critical-bug main

   # 修正・テスト
   git commit -m "fix: 重要なバグを修正"

   # mainとdevelopにマージ
   git checkout main
   git merge --no-ff hotfix/critical-bug
   git tag v1.0.1

   git checkout develop
   git merge --no-ff hotfix/critical-bug
   ```

### コミットメッセージ規約

```
<type>(<scope>): <subject>

<body>

<footer>
```

**Type:**

- `feat`: 新機能
- `fix`: バグ修正
- `docs`: ドキュメント更新
- `style`: コードスタイル修正
- `refactor`: リファクタリング
- `test`: テスト追加・修正
- `chore`: ビルド・設定変更

**例:**

```
feat(chat): メッセージ送信機能を追加

- Enterキーでの送信対応
- 自動スクロール機能
- メッセージ履歴表示

Closes #123
```

## ディレクトリ構造

```
hospitalChatBot/
├── .github/                    # GitHub Actions設定
│   └── workflows/
│       ├── ci.yml             # CI/CDパイプライン
│       └── codeql.yml         # セキュリティ解析
├── Views/                      # UIビュー
│   └── MainWindow.axaml       # メインウィンドウ
│   └── MainWindow.axaml.cs    # コードビハインド
├── Services/                   # ビジネスロジック（将来追加）
├── Models/                     # データモデル（将来追加）
├── Resources/                  # リソースファイル（将来追加）
│   ├── Images/                # 画像ファイル
│   └── Styles/                # スタイル定義
├── Tests/                      # テストファイル（将来追加）
│   ├── Unit/                  # ユニットテスト
│   └── Integration/           # 統合テスト
├── App.axaml                   # アプリケーション設定
├── App.axaml.cs               # アプリケーションコード
├── Program.cs                  # エントリーポイント
├── hospitalChatBot.csproj     # プロジェクトファイル
├── hospitalChatBot.sln        # ソリューションファイル
├── .gitignore                 # Git除外設定
├── .editorconfig              # エディタ設定
├── README.md                  # プロジェクト概要
└── DEVELOPMENT.md             # このファイル
```

## 開発ベストプラクティス

### コーディング規約

1. **命名規則**

   - クラス: `PascalCase` (例: `ChatService`)
   - メソッド: `PascalCase` (例: `SendMessage`)
   - プロパティ: `PascalCase` (例: `MessageText`)
   - フィールド: `_camelCase` (例: `_messageHistory`)
   - 変数: `camelCase` (例: `userInput`)

2. **ファイル構成**

   - 1 ファイル 1 クラスの原則
   - 関連する機能は同じディレクトリに配置
   - UI とロジックの分離

3. **コメント**
   ```csharp
   /// <summary>
   /// メッセージを送信し、ボットの返答を生成します
   /// </summary>
   /// <param name="message">送信するメッセージ</param>
   /// <returns>ボットの返答メッセージ</returns>
   public string SendMessage(string message)
   {
       // 実装
   }
   ```

### テスト戦略

1. **ユニットテスト**

   ```bash
   # テストプロジェクト作成
   dotnet new xunit -n hospitalChatBot.Tests
   dotnet add hospitalChatBot.Tests reference hospitalChatBot

   # テスト実行
   dotnet test
   ```

2. **テストカバレッジ**
   ```bash
   # カバレッジ測定
   dotnet test --collect:"XPlat Code Coverage"
   ```

### CI/CD

1. **自動ビルド**

   - プルリクエスト時の自動ビルド
   - テスト実行
   - コード品質チェック

2. **自動デプロイ**
   - main ブランチマージ時の自動リリース
   - 各プラットフォーム向けビルド

### パフォーマンス

1. **メモリ管理**

   - `using`文の適切な使用
   - イベントハンドラーの適切な解除
   - 大量データの効率的な処理

2. **UI 応答性**
   - 非同期処理の活用
   - UI スレッドのブロック回避

### セキュリティ

1. **入力検証**

   - ユーザー入力の適切な検証
   - SQL インジェクション対策（将来の DB 連携時）

2. **依存関係管理**
   - 定期的なパッケージ更新
   - 脆弱性スキャン

## 開発環境設定

### VS Code 設定

`.vscode/settings.json`:

```json
{
  "dotnet.defaultSolution": "hospitalChatBot.sln",
  "omnisharp.enableRoslynAnalyzers": true,
  "editor.formatOnSave": true,
  "files.exclude": {
    "**/bin": true,
    "**/obj": true
  }
}
```

### EditorConfig

`.editorconfig`:

```ini
root = true

[*]
charset = utf-8
end_of_line = lf
insert_final_newline = true
trim_trailing_whitespace = true

[*.cs]
indent_style = space
indent_size = 4

[*.{axaml,xaml}]
indent_style = space
indent_size = 2
```

## トラブルシューティング

### よくある問題

1. **ビルドエラー**

   ```bash
   # キャッシュクリア
   dotnet clean
   dotnet restore
   dotnet build
   ```

2. **Avalonia 関連エラー**

   ```bash
   # パッケージ再インストール
   dotnet remove package Avalonia
   dotnet add package Avalonia --version 11.0.10
   ```

3. **macOS 固有の問題**
   - Xcode コマンドラインツールの確認
   - 権限設定の確認

### デバッグ方法

1. **ログ出力**

   ```csharp
   Console.WriteLine($"Debug: {message}");
   System.Diagnostics.Debug.WriteLine($"Debug: {message}");
   ```

2. **ブレークポイント**
   - VS Code: F9 でブレークポイント設定
   - デバッグ実行: F5

## リリース手順

1. **バージョン更新**

   - `hospitalChatBot.csproj`の Version を更新
   - CHANGELOG の更新

2. **ビルド・テスト**

   ```bash
   dotnet test
   dotnet build --configuration Release
   ```

3. **リリース作成**

   ```bash
   git tag v1.0.0
   git push origin v1.0.0
   ```

4. **配布ファイル作成**
   ```bash
   # 各プラットフォーム向けビルド
   dotnet publish -c Release -r osx-x64 --self-contained
   dotnet publish -c Release -r osx-arm64 --self-contained
   dotnet publish -c Release -r win-x64 --self-contained
   dotnet publish -c Release -r linux-x64 --self-contained
   ```
