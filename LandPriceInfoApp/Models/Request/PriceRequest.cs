using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LandPriceInfoApp.Models.Request
{
    public class PriceRequest
    {
        /// <summary>
        /// 価格情報区分コード
        /// 形式はNN（数字2桁）
        /// 01 … 不動産取引価格情報のみ
        /// 02 … 成約価格情報のみ
        /// 未指定 … 不動産取引価格情報と成約価格情報の両方
        /// </summary>
        public string? PriceClassification { get; set; }

        /// <summary>
        /// 取引時期（年）※必須
        /// 形式はYYYY（数字4桁）
        /// YYYY … 西暦
        /// ※取引価格は2005（2005年は第3四半期（7~9月）と第4四半期（10~12月）のみ）より指定可能
        /// ※成約価格は2021より指定可能
        /// </summary>
        public int Year { get; set; }


        /// <summary>
        /// 取引時期（四半期）
        /// 形式はN（数字1桁）
        /// N … 1～4（1:1月～3月、2:4月～6月、3:7月～9月、4:10月～12月）
        /// </summary>
        public string? Quarter { get; set; }


        /// <summary>
        /// 都道府県コード
        /// 形式はNN（数字2桁）
        /// NN … 都道府県コード
        /// 都道府県コードの詳細は、「5. 都道府県内市区町村一覧取得API」の＜参考＞を参照。	
        /// </summary>
        public string? Area { get; set; }


        /// <summary>
        /// 市区町村コード
        /// 形式はNNNNN（数字5桁）
        /// NNNNN … 全国地方公共団体コードの上5桁
        /// </summary>
        public string? City { get; set; }


        /// <summary>
        /// 駅コード
        /// 形式はNNNNNN（数字6桁）
        /// NNNNNN … 駅コード
        /// 国土数値情報の駅データ（鉄道データの下位クラス）のグループコード（N02_005g）を指定します。
        /// https://nlftp.mlit.go.jp/ksj/gml/datalist/KsjTmplt-N02-v3_1.htmlを参照。
        /// </summary>
        public string? Station { get; set; }


        /// <summary>
        /// 出力結果の言語
        /// ja…日本語
        /// en…英語
        /// 未指定…日本語
        /// </summary>
        public string Language { get; set; } = "ja";
    }
}
