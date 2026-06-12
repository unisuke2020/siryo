# WPF 2ペインファイラー 設計仕様

## 概要

C# / WPF で実装する2ペイン構成のファイルマネージャー。MVVMパターンを採用し、Windows標準のキーボードショートカットで操作する。

## アーキテクチャ

MVVMパターン。`PaneViewModel` がファイル操作ロジックを持ち、View はバインディングのみ担当。

```
WpfFiler/
├── Models/
│   ├── FileSystemItem.cs       # ファイル/フォルダのデータモデル
│   └── ArchiveService.cs       # ZIP圧縮・展開
├── ViewModels/
│   ├── MainViewModel.cs        # 2ペイン管理・アクティブペイン制御
│   ├── PaneViewModel.cs        # 各ペインのナビゲーション・選択状態
│   └── RelayCommand.cs         # ICommand実装
├── Views/
│   ├── MainWindow.xaml         # 2ペインレイアウト・メニュー・ステータスバー
│   └── PaneView.xaml           # ファイルリスト・サムネイル切替
└── Services/
    ├── FileOperationService.cs  # コピー・移動・削除・リネーム
    └── SearchService.cs         # ファイル検索
```

**データフロー**: `PaneViewModel` が `FileOperationService` を呼び出し → 結果を `ObservableCollection<FileSystemItem>` に反映 → `PaneView` がバインディングで自動更新。

## 主要コンポーネント

### FileSystemItem（Model）
- プロパティ: `Name`, `FullPath`, `Size`, `LastModified`, `IsDirectory`, `Extension`
- サムネイル用: `ImageSource Thumbnail`（画像ファイルのみ遅延ロード）

### PaneViewModel
- `CurrentPath` — 現在のディレクトリパス
- `Items: ObservableCollection<FileSystemItem>` — 表示中のファイル一覧
- `SelectedItem` / `SelectedItems`（複数選択対応）
- `ViewMode` — リスト表示 / サムネイル表示の切替
- コマンド: `NavigateCommand`, `GoUpCommand`, `RefreshCommand`

### MainViewModel
- `LeftPane`, `RightPane`: PaneViewModel
- `ActivePane` — フォーカス中のペインを追跡
- コマンド: `CopyCommand`, `MoveCommand`, `DeleteCommand`, `SearchCommand`, `NewFolderCommand`
- コピー先は常に「非アクティブペインの CurrentPath」

### FileOperationService
- 非同期実行（`async/await`）でUIをブロックしない
- 進捗通知: `IProgress<int>` でプログレスバー表示

## UI・操作

### レイアウト
- 上部: メニューバー（ファイル・編集・表示・ツール）
- 中央: GridSplitter で左右2ペイン（幅調整可能）
- 下部: ステータスバー（選択ファイル数・合計サイズ）

### PaneView
- 上部: アドレスバー（パス直接入力 + 履歴ドロップダウン）
- リスト表示: `ListView` — 名前・サイズ・更新日時・種類の列ソート対応
- サムネイル表示: `WrapPanel` + `Image`（F6 で切替）
- `..` 行で親フォルダへ移動

### キーボードショートカット

| キー | 操作 |
|------|------|
| Enter | フォルダを開く / ファイルを既定アプリで開く |
| Backspace | 親フォルダへ |
| F2 | リネーム |
| F5 | コピー |
| F6 | サムネイル/リスト切替 |
| F7 | 新規フォルダ |
| Delete | 削除（確認ダイアログ） |
| Ctrl+F | 検索 |
| Ctrl+A | 全選択 |
| Tab | 左右ペイン切替 |

## エラーハンドリング

- ファイル操作失敗（アクセス拒否・パスなし）→ `MessageBox` でエラー内容を表示、操作を中断
- 削除・上書きは必ず確認ダイアログを表示
- アーカイブ操作は `try/catch` で失敗時にステータスバーにエラー表示

## 技術スタック

- .NET 8 / C#
- WPF（Windows Presentation Foundation）
- `System.IO.Compression` — ZIP操作
- `CommunityToolkit.Mvvm`（推奨） — RelayCommand・ObservableObject の簡略化
