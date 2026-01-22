using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LandPriceInfoApp.Models.Response
{
    public class PriceItem
    {
        /// <summary>
        /// 取引の種類
        /// </summary>
        [DisplayName("取引の種類")]
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [DisplayName("地域")]
        [JsonPropertyName("Region")]
        public string? Region { get; set; }

        /// <summary>
        /// 市区町村コード
        /// </summary>
        [DisplayName("市区町村コード")]
        [JsonPropertyName("MunicipalityCode")]
        public string? MunicipalityCode { get; set; }

        /// <summary>
        /// 都道府県名
        /// </summary>
        [DisplayName("都道府県名")]
        [JsonPropertyName("Prefecture")]
        public string? Prefecture { get; set; }

        /// <summary>
        /// 市区町村名
        /// </summary>
        [DisplayName("市区町村名")]
        [JsonPropertyName("Municipality")]
        public string? Municipality { get; set; }

        /// <summary>
        /// 地区名
        /// </summary>
        [DisplayName("地区名")]
        [JsonPropertyName("DistrictName")]
        public string? DistrictName { get; set; }

        /// <summary>
        /// 取引価格
        /// </summary>
        [DisplayName("取引価格")]
        [JsonPropertyName("TradePrice")]
        public string? TradePrice { get; set; }

        /// <summary>
        /// 坪単価
        /// </summary>
        [DisplayName("坪単価")]
        [JsonPropertyName("PricePerUnit")]
        public string? PricePerUnit { get; set; }

        /// <summary>
        /// 間取り
        /// </summary>
        [DisplayName("間取り")]
        [JsonPropertyName("FloorPlan")]
        public string? FloorPlan { get; set; }

        /// <summary>
        /// 面積（平方メートル）
        /// </summary>
        [DisplayName("面積（平方メートル）")]
        [JsonPropertyName("Area")]
        public string? Area { get; set; }

        /// <summary>
        /// 取引価格（平方メートル単価）
        /// </summary>
        [DisplayName("取引価格（平方メートル単価）")]
        [JsonPropertyName("UnitPrice")]
        public string? UnitPrice { get; set; }

        /// <summary>
        /// 土地の形状
        /// </summary>
        [DisplayName("土地の形状")]
        [JsonPropertyName("LandShape")]
        public string? LandShape { get; set; }

        /// <summary>
        /// 間口
        /// </summary>
        [DisplayName("間口")]
        [JsonPropertyName("Frontage")]
        public string? Frontage { get; set; }

        /// <summary>
        /// 延床面積（平方メートル）
        /// </summary>
        [DisplayName("延床面積（平方メートル）")]
        [JsonPropertyName("TotalFloorArea")]
        public string? TotalFloorArea { get; set; }

        /// <summary>
        /// 建築年
        /// </summary>
        [DisplayName("建築年")]
        [JsonPropertyName("BuildingYear")]
        public string? BuildingYear { get; set; }

        /// <summary>
        /// 建物の構造
        /// </summary>
        [DisplayName("建物の構造")]
        [JsonPropertyName("Structure")]
        public string? Structure { get; set; }

        /// <summary>
        /// 用途
        /// </summary>
        [DisplayName("用途")]
        [JsonPropertyName("Use")]
        public string? Use { get; set; }

        /// <summary>
        /// 今後の利用目的
        /// </summary>
        [DisplayName("今後の利用目的")]
        [JsonPropertyName("Purpose")]
        public string? Purpose { get; set; }

        /// <summary>
        /// 前面道路：方位
        /// </summary>
        [DisplayName("前面道路：方位")]
        [JsonPropertyName("Direction")]
        public string? Direction { get; set; }

        /// <summary>
        /// 前面道路：種類
        /// </summary>
        [DisplayName("前面道路：種類")]
        [JsonPropertyName("Classification")]
        public string? Classification { get; set; }

        /// <summary>
        /// 前面道路：幅員
        /// </summary>
        [DisplayName("前面道路：幅員")]
        [JsonPropertyName("Breadth")]
        public string? Breadth { get; set; }

        /// <summary>
        /// 都市計画
        /// </summary>
        [DisplayName("都市計画")]
        [JsonPropertyName("CityPlanning")]
        public string? CityPlanning { get; set; }

        /// <summary>
        /// 建蔽率（％）
        /// </summary>
        [DisplayName("建蔽率（％）")]
        [JsonPropertyName("CoverageRatio")]
        public string? CoverageRatio { get; set; }

        /// <summary>
        /// 容積率（％）
        /// </summary>
        [DisplayName("容積率（％）")]
        [JsonPropertyName("FloorAreaRatio")]
        public string? FloorAreaRatio { get; set; }

        /// <summary>
        /// 取引時点
        /// </summary>
        [DisplayName("取引時点")]
        [JsonPropertyName("Period")]
        public string? Period { get; set; }

        /// <summary>
        /// 改装
        /// </summary>
        [DisplayName("改装")]
        [JsonPropertyName("Renovation")]
        public string? Renovation { get; set; }

        /// <summary>
        /// 取引の事情等
        /// </summary>
        [DisplayName("取引の事情等")]
        [JsonPropertyName("Remarks")]
        public string? Remarks { get; set; }

        /// <summary>
        /// 価格情報区分
        /// </summary>
        [DisplayName("価格情報区分")]
        [JsonPropertyName("PriceCategory")]
        public string? PriceCategory { get; set; }

        /// <summary>
        /// 地区コード
        /// </summary>
        [DisplayName("地区コード")]
        [JsonPropertyName("DistrictCode")]
        public string? DistrictCode { get; set; }
    }
}
