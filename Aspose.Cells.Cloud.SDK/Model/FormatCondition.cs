// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="FormatCondition.cs">
//   Copyright (c) 2026 Aspose.Cells Cloud
// </copyright>
// <summary>
//   Permission is hereby granted, free of charge, to any person obtaining a copy
//  of this software and associated documentation files (the "Software"), to deal
//  in the Software without restriction, including without limitation the rights
//  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//  copies of the Software, and to permit persons to whom the Software is
//  furnished to do so, subject to the following conditions:
// 
//  The above copyright notice and this permission notice shall be included in all
//  copies or substantial portions of the Software.
// 
//  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
//  SOFTWARE.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Aspose.Cells.Cloud.SDK.Model
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Represents conditional formatting condition.
    /// </summary>
    public class FormatCondition : LinkElement
    {
        /// <summary>
        /// The priority of this conditional formatting rule. This value is used to determine which
        /// format should be evaluated and rendered. Lower numeric values are higher priority than
        /// higher numeric values, where '1' is the highest priority.
        /// </summary>
        [JsonPropertyName("Priority")]
        public int? Priority { get; set; }

        /// <summary>
        /// Gets and sets whether the conditional format Type.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// True, no rules with lower priority may be applied over this rule, when this rule evaluates to true.
        /// Only applies for Excel 2007;
        /// </summary>
        [JsonPropertyName("StopIfTrue")]
        public bool? StopIfTrue { get; set; }

        /// <summary>
        /// Get the conditional formatting's "AboveAverage" instance.                         The default
        /// instance's rule highlights cells that are                          above the average for all values
        /// in the range.                         Valid only for type = AboveAverage.
        /// </summary>
        [JsonPropertyName("AboveAverage")]
        public AboveAverage? AboveAverage { get; set; }

        /// <summary>
        /// Get the conditional formatting's "ColorScale" instance.                         The default instance
        /// is a "green-yellow-red" 3ColorScale .                         Valid only for type = ColorScale.
        /// </summary>
        [JsonPropertyName("ColorScale")]
        public ColorScale? ColorScale { get; set; }

        /// <summary>
        /// Get the conditional formatting's "DataBar" instance.                         The default instance's
        /// color is blue.                         Valid only for type is DataBar.
        /// </summary>
        [JsonPropertyName("DataBar")]
        public DataBar? DataBar { get; set; }

        /// <summary>
        /// Gets and sets the value or expression associated with conditional formatting.
        /// </summary>
        [JsonPropertyName("Formula1")]
        public string? Formula1 { get; set; }

        /// <summary>
        /// Gets and sets the value or expression associated with conditional formatting.
        /// </summary>
        [JsonPropertyName("Formula2")]
        public string? Formula2 { get; set; }

        /// <summary>
        /// Get the conditional formatting's "IconSet" instance.                         The default instance's
        /// IconSetType is TrafficLights31.                         Valid only for type = IconSet.
        /// </summary>
        [JsonPropertyName("IconSet")]
        public IconSet? IconSet { get; set; }

        /// <summary>
        /// Gets and sets the conditional format operator type.
        /// </summary>
        [JsonPropertyName("Operator")]
        public string? Operator { get; set; }

        /// <summary>
        /// Gets or setts style of conditional formatted cell ranges.
        /// </summary>
        [JsonPropertyName("Style")]
        public Style? Style { get; set; }

        /// <summary>
        /// The text value in a "text contains" conditional formatting rule.                          Valid only
        /// for type = containsText, notContainsText, beginsWith and endsWith.                         The
        /// default value is null.
        /// </summary>
        [JsonPropertyName("Text")]
        public string? Text { get; set; }

        /// <summary>
        /// The applicable time period in a "date occurring…" conditional formatting rule.
        /// Valid only for type = timePeriod.                         The default value is TimePeriodType.Today.
        /// </summary>
        [JsonPropertyName("TimePeriod")]
        public string? TimePeriod { get; set; }

        /// <summary>
        /// Get the conditional formatting's "Top10" instance.                         The default instance's
        /// rule highlights cells whose                         values fall in the top 10 bracket.
        /// Valid only for type is Top10.
        /// </summary>
        [JsonPropertyName("Top10")]
        public Top10? Top10 { get; set; }

    }
}
