using System;
using System.Numerics;
using OpenTabletDriver.Plugin.Attributes;
using OpenTabletDriver.Plugin.Tablet;
using OpenTabletDriver.Plugin.Output;

namespace slimy_scylla;

[PluginName("Slimy Scylla Rotation Smoothing Moving Average")]
public sealed class slimy_scylla_rotation_smoothing_moving_average : slimy_scylla_base
{
    private List<int> last_rotations = [];

    private int moving_average(int rotation) {
        last_rotations.Add(rotation);
        while (last_rotations.Count > amount) {
            last_rotations.RemoveAt(0);
        }
        while (last_rotations.Count < amount) {
            last_rotations.Add(rotation);
        }

        int total = new();
        foreach (int last_rotation in last_rotations) {
            total += last_rotation;
        }

        rotation = total / last_rotations.Count;

        return rotation;
    }

    public override event Action<IDeviceReport>? Emit;
    public override void Consume(IDeviceReport? device_report)
    {
        if (device_report == null) return;

        if (device_report is ITabletReport tablet_report) {
            if (tablet_report.Pressure == 0 && !apply_to_hover) {
                last_rotations = [];
                Emit?.Invoke(device_report);
                return;
            }
        }

        if (device_report is IRotationReport report) {
            report.Rotation = moving_average(report.Rotation);
            device_report = report;
        }
        Emit?.Invoke(device_report);
    }
    public override PipelinePosition Position => PipelinePosition.PreTransform;

    [Property("Amount"), DefaultPropertyValue(10), ToolTip
        ("Amount: Min: 2, Max: 200, Default: 10\n" +
        "The number of reports to average. The higher the value, the higher the smoothing.")]
    public int amount { set; get; }

    [BooleanProperty("Apply to Hover", ""), ToolTip
        ("Apply to Hover: Min: False, Max: True, Default: False\n" +
        "When true, the smoothing is applied while hovering. When false, smoothing is turned off while hovering.")]
    public bool apply_to_hover { set; get; }
}