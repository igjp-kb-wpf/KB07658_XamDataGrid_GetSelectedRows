# XamDataGrid – 選択されている行を取得する方法

XamDataGrid で、選択されている行を取得するサンプルです。
`XamDataGrid.SelectedItems.Records` に選択中のレコードが入っているので、各 `DataRecord` の `Cells` から値を取り出します。

詳しい解説は、KB 記事「[XamDataGrid – 選択されている行を取得する方法](https://kb.jp.infragistics.com/?p=7658)」を参照してください。

## ポイント

- [MainWindow.xaml.cs](KB7658_SampleApp1/MainWindow.xaml.cs): `button1_Click` で `SelectedItems.Records` を列挙して、各レコードのセルの値を、デバッグ出力にカンマ区切りで書き出しています。
- [MainWindow.xaml](KB7658_SampleApp1/MainWindow.xaml): `XamDataGrid` と、選択行を取得するボタンを配置しています。

## 実行方法

Visual Studio でソリューション `KB7658_SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、NuGet パッケージ (`packages.config`) の `Infragistics.WPF`、`Infragistics.WPF.DataGrids`、`Infragistics.WPF.Editors` 21.2.9 を参照しています。パッケージの復元には、Infragistics の NuGet フィードが必要です。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
