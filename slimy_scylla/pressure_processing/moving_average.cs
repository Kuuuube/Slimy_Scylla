using System;
using System.Numerics;
using OpenTabletDriver.Plugin.Attributes;
using OpenTabletDriver.Plugin.Tablet;
using OpenTabletDriver.Plugin.Output;

namespace slimy_scylla;

[PluginName("Slimy Scylla Pressure Processing Moving Average")]
public sealed class slimy_scylla_pressure_processing_moving_average : slimy_scylla_base
{
    private List<uint> last_pressures = [];

    private uint moving_average(uint pressure) {
        last_pressures.Add(pressure);
        while (last_pressures.Count > amount) {
            last_pressures.RemoveAt(0);
        }
        while (last_pressures.Count < amount) {
            last_pressures.Add(pressure);
        }

        uint total = 0;
        foreach (uint last_pressure in last_pressures) {
            total += last_pressure;
        }

        pressure = total / (uint)last_pressures.Count;
        return pressure;
    }

    public override event Action<IDeviceReport>? Emit;
    public override void Consume(IDeviceReport? device_report)
    {
        if (device_report == null) return;

        if (device_report is ITabletReport report) {
            if (report.Pressure == 0) {
                last_pressures = [];
                Emit?.Invoke(device_report);
                return;
            }
            report.Pressure = moving_average(report.Pressure);
            device_report = report;
        }

        Emit?.Invoke(device_report);
    }
    public override PipelinePosition Position => PipelinePosition.PreTransform;

    [Property("Amount"), DefaultPropertyValue(10), ToolTip
        ("Amount: Min: 2, Max: 200, Default: 10\n" +
        "The number of reports to average. The higher the value, the higher the smoothing.")]
    public int amount { set; get; }
}