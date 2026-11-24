// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="MergeQueries.cs">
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
    /// Represents merge quesies.
    /// </summary>
    public class MergeQueries : AppliedOperate
    {
        /// <summary>Creates a new <see cref="MergeQueries" /> and fills the
        /// inherited AppliedOperateType discriminator with this type's own name,
        /// which is what the service dispatches on.</summary>
        public MergeQueries()
        {
            this.AppliedOperateType = "MergeQueries";
        }

        /// <summary>
        /// Indicates the name of the data query , it is matched in the data query set.
        /// </summary>
        [JsonPropertyName("DataQueryNameA")]
        public string? DataQueryNameA { get; set; }

        /// <summary>
        /// Represents index field  of DataA.
        /// </summary>
        [JsonPropertyName("DataAIndexField")]
        public string? DataAIndexField { get; set; }

        /// <summary>
        /// Indicates the name of the data query , it is matched in the data query set.
        /// </summary>
        [JsonPropertyName("DataQueryNameB")]
        public string? DataQueryNameB { get; set; }

        /// <summary>
        /// Represents index field  of DataB.
        /// </summary>
        [JsonPropertyName("DataBIndexField")]
        public string? DataBIndexField { get; set; }

        /// <summary>
        /// Represents ethods of data consolidation.
        /// </summary>
        [JsonPropertyName("JoinType")]
        public string? JoinType { get; set; }

    }
}
