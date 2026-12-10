using System;
using System.Numerics;
using OpenTabletDriver.Plugin.Attributes;
using OpenTabletDriver.Plugin.Tablet;
using OpenTabletDriver.Plugin.Output;

namespace slimy_scylla;

[PluginName("Slimy Scylla Rotation Smoothing Exponential Moving Average")]
public sealed class slimy_scylla_rotation_smoothing_exponential_moving_average : slimy_scylla_base
{
    private int? last_rotation = null;

    private int exponential_moving_average(int rotation) {
        //scale the smoothing amount by x^(0.02/x) to make the difference between different settings feels better
        //the perceptible difference in smoothing between settings when using an unscaled linear smoothing amount is not linear
        //when scaling exponentially, users should feel the difference between, for example, 0.2 and 0.4 or 0.6 and 0.8 much better
        float scaled_amount = (float)Math.Pow(amount, 0.02 / amount);
        if (last_rotation != null) {
            rotation = (int)(rotation * (1 - scaled_amount) + last_rotation * scaled_amount);
        }

        last_rotation = rotation;
        return rotation;
    }

    public override event Action<IDeviceReport>? Emit;
    public override void Consume(IDeviceReport? device_report)
    {
        if (device_report == null) return;

        if (device_report is ITabletReport tablet_report) {
            if (tablet_report.Pressure == 0 && !apply_to_hover) {
                last_rotation = null;
                Emit?.Invoke(device_report);
                return;
            }
        }

        if (device_report is IRotationReport report) {
            report.Rotation = exponential_moving_average(report.Rotation);
            device_report = report;
        }

        Emit?.Invoke(device_report);
    }
    public override PipelinePosition Position => PipelinePosition.PreTransform;

    [Property("Amount"), DefaultPropertyValue(0.1f), ToolTip
        ("Amount: Min: 0.00, Max: 1.00, Default: 0.10\n" +
        "Changes the amount of smoothing applied. The higher the value within the min and max, the higher the smoothing.")]
    public float amount { set; get; }

    [BooleanProperty("Apply to Hover", ""), ToolTip
        ("Apply to Hover: Min: False, Max: True, Default: False\n" +
        "When true, the smoothing is applied while hovering. When false, smoothing is turned off while hovering.")]
    public bool apply_to_hover { set; get; }
}