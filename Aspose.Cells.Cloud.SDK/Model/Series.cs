// --------------------------------------------------------------------------------------------------------------------
// <copyright company="Aspose" file="Series.cs">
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
    /// Encapsulates the object that represents a single data series in a chart.
    /// </summary>
    public class Series : LinkElement
    {
        /// <summary>
        /// Represents the background area of Series object.
        /// </summary>
        [JsonPropertyName("Area")]
        public Area? Area { get; set; }

        /// <summary>
        /// Gets or sets the 3D shape type used with the 3-D bar or column chart.
        /// </summary>
        [JsonPropertyName("Bar3DShapeType")]
        public string? Bar3DShapeType { get; set; }

        /// <summary>
        /// Represents border of Series object.
        /// </summary>
        [JsonPropertyName("Border")]
        public Line? Border { get; set; }

        /// <summary>
        /// Gets or sets the scale factor for bubbles in the specified chart group.                          It
        /// can be an integer value from 0 (zero) to 300,                          corresponding to a percentage
        /// of the default size.                         Applies only to bubble charts.
        /// </summary>
        [JsonPropertyName("BubbleScale")]
        public int? BubbleScale { get; set; }

        /// <summary>
        /// Gets or sets the bubble sizes values of the chart series.
        /// </summary>
        [JsonPropertyName("BubbleSizes")]
        public string? BubbleSizes { get; set; }

        /// <summary>
        /// Gets the number of the data values.
        /// </summary>
        [JsonPropertyName("CountOfDataValues")]
        public int? CountOfDataValues { get; set; }

        /// <summary>
        /// Represents the DataLabels object for the specified ASeries.
        /// </summary>
        [JsonPropertyName("DataLabels")]
        public DataLabels? DataLabels { get; set; }

        /// <summary>
        /// Gets the series's name that displays on the chart graph.
        /// </summary>
        [JsonPropertyName("DisplayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Returns or sets the size of the hole in a doughnut chart group.                          The hole
        /// size is expressed as a percentage of the chart size, between 10 and 90 percent.
        /// </summary>
        [JsonPropertyName("DoughnutHoleSize")]
        public int? DoughnutHoleSize { get; set; }

        /// <summary>
        /// Returns a  object that represents the down bars on a line chart.                         Applies
        /// only to line charts.
        /// </summary>
        [JsonPropertyName("DownBars")]
        public DropBars? DownBars { get; set; }

        /// <summary>
        /// Returns a  object that represents the drop lines for a series on the line chart or area chart.
        /// Applies only to line chart or area charts.
        /// </summary>
        [JsonPropertyName("DropLines")]
        public Line? DropLines { get; set; }

        /// <summary>
        /// The distance of an open pie slice from the center of the pie chart is expressed as a percentage of
        /// the pie diameter.
        /// </summary>
        [JsonPropertyName("Explosion")]
        public int? Explosion { get; set; }

        /// <summary>
        /// Gets or sets the angle of the first pie-chart or doughnut-chart slice, in degrees (clockwise from
        /// vertical).                          Applies only to pie, 3-D pie, and doughnut charts, 0 to 360.
        /// </summary>
        [JsonPropertyName("FirstSliceAngle")]
        public int? FirstSliceAngle { get; set; }

        /// <summary>
        /// Returns or sets the space between bar or column clusters, as a percentage of the bar or column
        /// width.                         The value of this property must be between 0 and 500.
        /// </summary>
        [JsonPropertyName("GapWidth")]
        public int? GapWidth { get; set; }

        /// <summary>
        /// True if the series has a three-dimensional appearance.                          Applies only to
        /// bubble charts.
        /// </summary>
        [JsonPropertyName("Has3DEffect")]
        public bool? Has3DEffect { get; set; }

        /// <summary>
        /// True if the chart has drop lines.                         Applies only to line chart or area charts.
        /// </summary>
        [JsonPropertyName("HasDropLines")]
        public bool? HasDropLines { get; set; }

        /// <summary>
        /// True if the line chart has high-low lines.                           Applies only to line charts.
        /// </summary>
        [JsonPropertyName("HasHiLoLines")]
        public bool? HasHiLoLines { get; set; }

        /// <summary>
        /// True if the series has leader lines.
        /// </summary>
        [JsonPropertyName("HasLeaderLines")]
        public bool? HasLeaderLines { get; set; }

        /// <summary>
        /// True if a radar chart has category axis labels. Applies only to radar charts.
        /// </summary>
        [JsonPropertyName("HasRadarAxisLabels")]
        public bool? HasRadarAxisLabels { get; set; }

        /// <summary>
        /// True if a stacked column chart or bar chart has series lines or                         if a Pie of
        /// Pie chart or Bar of Pie chart has connector lines between the two sections.
        /// Applies only to stacked column charts, bar charts, Pie of Pie charts, or Bar of Pie charts.
        /// </summary>
        [JsonPropertyName("HasSeriesLines")]
        public bool? HasSeriesLines { get; set; }

        /// <summary>
        /// True if a line chart has up and down bars.                         Applies only to line charts.
        /// </summary>
        [JsonPropertyName("HasUpDownBars")]
        public bool? HasUpDownBars { get; set; }

        /// <summary>
        /// Returns a HiLoLines object that represents the high-low lines for a series on a line chart.
        /// Applies only to line charts.
        /// </summary>
        [JsonPropertyName("HiLoLines")]
        public Line? HiLoLines { get; set; }

        /// <summary>
        /// Indicates whether the threshold value is automatic.
        /// </summary>
        [JsonPropertyName("IsAutoSplit")]
        public bool? IsAutoSplit { get; set; }

        /// <summary>
        /// Represents if the color of points is varied.                          The chart must contain only
        /// one series.
        /// </summary>
        [JsonPropertyName("IsColorVaried")]
        public bool? IsColorVaried { get; set; }

        /// <summary>
        /// Represents leader lines on a chart. Leader lines connect data labels to data points.
        /// This object isn’t a collection; there’s no object that represents a single leader line.
        /// </summary>
        [JsonPropertyName("LeaderLines")]
        public Line? LeaderLines { get; set; }

        /// <summary>
        /// Gets the legend entry according to this series.
        /// </summary>
        [JsonPropertyName("LegendEntry")]
        public LegendEntry? LegendEntry { get; set; }

        /// <summary>
        /// Gets the marker.
        /// </summary>
        [JsonPropertyName("Marker")]
        public Marker? Marker { get; set; }

        /// <summary>
        /// Gets or sets the name of the data series.
        /// </summary>
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        /// <summary>
        /// Specifies how bars and columns are positioned.                         Can be a value between – 100
        /// and 100.                          Applies only to 2-D bar and 2-D column charts.
        /// </summary>
        [JsonPropertyName("Overlap")]
        public int? Overlap { get; set; }

        /// <summary>
        /// Indicates if this series is plotted on second value axis.
        /// </summary>
        [JsonPropertyName("PlotOnSecondAxis")]
        public bool? PlotOnSecondAxis { get; set; }

        /// <summary>
        /// Gets the collection of points in a series in a chart.
        /// </summary>
        [JsonPropertyName("Points")]
        public LinkElement? Points { get; set; }

        /// <summary>
        /// Returns or sets the size of the secondary section of either a pie of pie chart or a bar of pie
        /// chart,                          as a percentage of the size of the primary pie.
        /// Can be a value from 5 to 200.
        /// </summary>
        [JsonPropertyName("SecondPlotSize")]
        public int? SecondPlotSize { get; set; }

        /// <summary>
        /// Returns a SeriesLines object that represents the series lines for a stacked bar chart or a stacked
        /// column chart.                         Applies only to stacked bar and stacked column charts.
        /// </summary>
        [JsonPropertyName("SeriesLines")]
        public Line? SeriesLines { get; set; }

        /// <summary>
        /// True if the series has a shadow.
        /// </summary>
        [JsonPropertyName("Shadow")]
        public bool? Shadow { get; set; }

        /// <summary>
        /// True if negative bubbles are shown for the chart group. Valid only for bubble charts.
        /// </summary>
        [JsonPropertyName("ShowNegativeBubbles")]
        public bool? ShowNegativeBubbles { get; set; }

        /// <summary>
        /// Gets or sets what the bubble size represents on a bubble chart.
        /// </summary>
        [JsonPropertyName("SizeRepresents")]
        public string? SizeRepresents { get; set; }

        /// <summary>
        /// Represents curve smoothing.                          True if curve smoothing is turned on for the
        /// line chart or scatter chart.                         Applies only to line and scatter connected by
        /// lines charts.
        /// </summary>
        [JsonPropertyName("Smooth")]
        public bool? Smooth { get; set; }

        /// <summary>
        /// Returns or sets a value that how to determine which data points are in the second pie or bar on a
        /// pie of pie or bar of                         pie chart.
        /// </summary>
        [JsonPropertyName("SplitType")]
        public string? SplitType { get; set; }

        /// <summary>
        /// Returns or sets a value that shall be used to determine which data points are in the second pie or
        /// bar on                         a pie of pie or bar of pie chart.
        /// </summary>
        [JsonPropertyName("SplitValue")]
        public double? SplitValue { get; set; }

        /// <summary>
        /// Returns an object that represents a collection of all the trendlines for the series.
        /// </summary>
        [JsonPropertyName("TrendLines")]
        public Trendlines? TrendLines { get; set; }

        /// <summary>
        /// Gets or sets a data series' type.
        /// </summary>
        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        /// <summary>
        /// Returns an DropBars object that represents the up bars on a line chart.
        /// Applies only to line charts.
        /// </summary>
        [JsonPropertyName("UpBars")]
        public DropBars? UpBars { get; set; }

        /// <summary>
        /// Represents the data of the chart series.
        /// </summary>
        [JsonPropertyName("Values")]
        public string? Values { get; set; }

        /// <summary>
        /// Represents X direction error bar of the series.
        /// </summary>
        [JsonPropertyName("XErrorBar")]
        public ErrorBar? XErrorBar { get; set; }

        /// <summary>
        /// Represents the x values of the chart series.
        /// </summary>
        [JsonPropertyName("XValues")]
        public string? XValues { get; set; }

        /// <summary>
        /// Represents Y direction error bar of the series.
        /// </summary>
        [JsonPropertyName("YErrorBar")]
        public ErrorBar? YErrorBar { get; set; }

    }
}
