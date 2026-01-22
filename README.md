# 不動産情報ライブラリ

## **不動産価格（取引価格・成約価格）情報取得API**

下記URLが不動産情報ライブラリのリファレンスマニュアルです

<ins>https://www.reinfolib.mlit.go.jp/help/apiManual/</ins>

## 実行時の注意
下記修正すればとりあえず.csvファイルを取得できます。

1. appsetting.json内のAPIを修正
```
{
  "LandPriceInfoAppApi": {
    "BaseUrl": "https://www.reinfolib.mlit.go.jp/ex-api/external",
    "Headers": {
      "Accept": "application/json",
      "Accept-Encoding": "gzip",
      "Ocp-Apim-Subscription-Key": "YOUR_API_KEY" ←ここを自身のAPIKEYに変更
    }
  }
}
```

binとバッチファイルがあればとりあえず取得できます。
