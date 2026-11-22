using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weather.Models
{
    public class GeoResponse
    {
        [JsonProperty("results")]
        public List<GeoLocation> Results { get; set; }
    }

    public class GeoLocation
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("latitude")]
        public double Latitude { get; set; }
        [JsonProperty("longitude")]
        public double Longitude { get; set; }
        [JsonProperty("country")]
        public string Country { get; set; }
        [JsonProperty("admin1")]
        public string Region { get; set; }

        public string FullName
        {
            get
            {
                return string.Join(", ", new[] { Name, Region, Country }.Where(x => !string.IsNullOrEmpty(x)));
            }
        }
    }
}
