using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LandPriceInfoApp.Models.Response
{
    public class PriceResponse
    {
        public string? Status { get; set; }
        public List<PriceItem> Data { get; set; }
    }
}
