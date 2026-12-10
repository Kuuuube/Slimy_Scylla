using System;
using System.Numerics;
using OpenTabletDriver.Plugin.Attributes;
using OpenTabletDriver.Plugin.Tablet;
using OpenTabletDriver.Plugin.Output;

namespace slimy_scylla;

[PluginName("Slimy Scylla Pressure Processing Fixed Value")]
public sealed class slimy_scylla_pressure_processing_fixed_value : slimy_scylla_base
{
    public override event Action<IDeviceReport>? Emit;
    public override void Consume(IDeviceReport? device_report)
    {
        if (device_report == null) return;

        if (device_report is ITabletReport report) {
            if (report.Pressure == 0) {
                Emit?.Invoke(device_report);
                return;
            }
            report.Pressure = (uint)(value_percent / 100 * get_max_pressure());
            device_report = report;
        }

        Emit?.Invoke(device_report);
    }
    public override PipelinePosition Position => PipelinePosition.PreTransform;

    [Property("Value"), DefaultPropertyValue(22f), Unit("%"), ToolTip
        ("Value: Min: 0%, Max: 100%, Default: 22%\n" +
        "The pressure percent to set pressure to.")]
    public float value_percent { set; get; }
}