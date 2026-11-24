// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="TickLabels.cs">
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
    /// Represents the tick-mark labels associated with tick marks on a chart axis.
    /// </summary>
    public class TickLabels : LinkElement
    {
        /// <summary>
        /// True if the text in the object changes font size when the object size changes. The default value is
        /// True.
        /// </summary>
        [JsonPropertyName("AutoScaleFont")]
        public bool? AutoScaleFont { get; set; }

        /// <summary>
        /// Gets and sets the display mode of the background
        /// </summary>
        [JsonPropertyName("BackgroundMode")]
        public string? BackgroundMode { get; set; }

        /// <summary>
        /// Returns a  object that represents the font of the specified TickLabels object.
        /// </summary>
        [JsonPropertyName("Font")]
        public Font? Font { get; set; }

        /// <summary>
        /// Represents the format number for the TickLabels object.
        /// </summary>
        [JsonPropertyName("Number")]
        public int? Number { get; set; }

        /// <summary>
        /// Represents the format string for the TickLabels object.
        /// </summary>
        [JsonPropertyName("NumberFormat")]
        public string? NumberFormat { get; set; }

        /// <summary>
        /// True if the number format is linked to the cells                          (so that the number format
        /// changes in the labels when it changes in the cells).
        /// </summary>
        [JsonPropertyName("NumberFormatLinked")]
        public bool? NumberFormatLinked { get; set; }

        /// <summary>
        /// Gets and sets the distance of labels from the axis.
        /// </summary>
        [JsonPropertyName("Offset")]
        public int? Offset { get; set; }

        /// <summary>
        /// Represents text rotation angle in clockwise.
        /// </summary>
        [JsonPropertyName("RotationAngle")]
        public int? RotationAngle { get; set; }

        /// <summary>
        /// Represents text reading order.
        /// </summary>
        [JsonPropertyName("TextDirection")]
        public string? TextDirection { get; set; }

        /// <summary>
        /// Represents text reading order.
        /// </summary>
        [JsonPropertyName("ReadingOrder")]
        public string? ReadingOrder { get; set; }

        /// <summary>
        /// Gets and sets the direction of text.
        /// </summary>
        [JsonPropertyName("DirectionType")]
        public string? DirectionType { get; set; }

    }
}
