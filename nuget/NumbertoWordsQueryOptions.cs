using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.NumbertoWords
{
    /// <summary>
    /// Query options for the Number to Words API
    /// </summary>
    public class NumbertoWordsQueryOptions
    {
        /// <summary>
        /// The number to convert to words
        /// </summary>
        [JsonProperty("number")]
        public double Number { get; set; }

        /// <summary>
        /// Currency for the currencyWords block: USD (default), CAD, AUD, NZD, EUR, GBP, INR or ZAR. INR amounts are worded in lakh and crore
        /// </summary>
        [JsonProperty("currency")]
        public string Currency { get; set; }
    }
}
