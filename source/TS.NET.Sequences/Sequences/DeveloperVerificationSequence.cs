using TS.NET.Sequencer;

namespace TS.NET.Sequences;

public class DeveloperVerificationSequence : Sequence
{
    public FactoryVariables Variables { get; private set; }

    public DeveloperVerificationSequence(ModalUiContext modalUiContext, FactoryVariables variables)
    {
        Name = "Developer verification";
        Version = "1.0";
        Variables = variables;
        AddSteps(modalUiContext);
        SetStepIndices();
    }

    private void AddSteps(ModalUiContext modalUiContext)
    {
        Steps =
        [
            new ModalDialogStep("Cable check", modalUiContext)
            {
                Title = "Cable check",
                Message = "Are cables connected from 2x signal generators to channel 1-4?",
                Buttons = DialogButtons.YesNo, 
                Icon = DialogIcon.Question
            },
            new InitialiseDeviceStep("Initialise device", Variables),
            new InitialiseSigGensStep("Initialise signal generators", Variables),
            new LoadCalibrationFromUserCalStep("Load calibration from device", Variables),

            new WarmupStep("Warmup device", Variables, 40 * 60)
            { 
                Skip = true, 
                AllowSkip = true 
            },

            new BodePlotStep("Channel 1 - Attenuator off, DC coupling", Variables)
            {
                ChannelIndex = 0,
                ChannelsEnabled = [0],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 10,
                Attenuator = false,
                Coupling = ThunderscopeCoupling.DC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new BodePlotStep("Channel 1 - Attenuator off, AC coupling", Variables)
            {
                ChannelIndex = 0,
                ChannelsEnabled = [0],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 10,
                Attenuator = false,
                Coupling = ThunderscopeCoupling.AC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new CombinedSeriesStep("Channel 1 - Attenuator off", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 1 - Attenuator off, DC coupling"},
                    new SeriesReference(){StepName = "Channel 1 - Attenuator off, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },            
            new BodePlotStep("Channel 2 - Attenuator off, DC coupling", Variables)
            {
                ChannelIndex = 1,
                ChannelsEnabled = [1],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 10,
                Attenuator = false,
                Coupling = ThunderscopeCoupling.DC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new BodePlotStep("Channel 2 - Attenuator off, AC coupling", Variables)
            {
                ChannelIndex = 1,
                ChannelsEnabled = [1],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 10,
                Attenuator = false,
                Coupling = ThunderscopeCoupling.AC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new CombinedSeriesStep("Channel 2 - Attenuator off", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 2 - Attenuator off, DC coupling"},
                    new SeriesReference(){StepName = "Channel 2 - Attenuator off, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },            
            new BodePlotStep("Channel 3 - Attenuator off, DC coupling", Variables)
            {
                ChannelIndex = 2,
                ChannelsEnabled = [2],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 10,
                Attenuator = false,
                Coupling = ThunderscopeCoupling.DC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new BodePlotStep("Channel 3 - Attenuator off, AC coupling", Variables)
            {
                ChannelIndex = 2,
                ChannelsEnabled = [2],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 10,
                Attenuator = false,
                Coupling = ThunderscopeCoupling.AC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new CombinedSeriesStep("Channel 3 - Attenuator off", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 3 - Attenuator off, DC coupling"},
                    new SeriesReference(){StepName = "Channel 3 - Attenuator off, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },
            new BodePlotStep("Channel 4 - Attenuator off, DC coupling", Variables)
            {
                ChannelIndex = 3,
                ChannelsEnabled = [3],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 10,
                Attenuator = false,
                Coupling = ThunderscopeCoupling.DC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new BodePlotStep("Channel 4 - Attenuator off, AC coupling", Variables)
            {
                ChannelIndex = 3,
                ChannelsEnabled = [3],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 10,
                Attenuator = false,
                Coupling = ThunderscopeCoupling.AC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new CombinedSeriesStep("Channel 4 - Attenuator off", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 4 - Attenuator off, DC coupling"},
                    new SeriesReference(){StepName = "Channel 4 - Attenuator off, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },            
            new CombinedSeriesStep("Combined - Attenuator off, DC Coupling", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 1 - Attenuator off, DC coupling"},
                    new SeriesReference(){StepName = "Channel 2 - Attenuator off, DC coupling"},
                    new SeriesReference(){StepName = "Channel 3 - Attenuator off, DC coupling"},
                    new SeriesReference(){StepName = "Channel 4 - Attenuator off, DC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },

            new CombinedSeriesStep("Combined - Attenuator off, AC coupling", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 1 - Attenuator off, AC coupling"},
                    new SeriesReference(){StepName = "Channel 2 - Attenuator off, AC coupling"},
                    new SeriesReference(){StepName = "Channel 3 - Attenuator off, AC coupling"},
                    new SeriesReference(){StepName = "Channel 4 - Attenuator off, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },

            // Note: SDG has 5 Vpp limit for frequencies above 10 MHz, use correct pregamp gain & ladder setting.
            new BodePlotStep("Channel 1 - Attenuator on, DC coupling", Variables)
            {
                ChannelIndex = 0,
                ChannelsEnabled = [0],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 1,
                Attenuator = true,
                Coupling = ThunderscopeCoupling.DC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new BodePlotStep("Channel 1 - Attenuator on, AC coupling", Variables)
            {
                ChannelIndex = 0,
                ChannelsEnabled = [0],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 1,
                Attenuator = true,
                Coupling = ThunderscopeCoupling.AC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new CombinedSeriesStep("Channel 1 - Attenuator on", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 1 - Attenuator on, DC coupling"},
                    new SeriesReference(){StepName = "Channel 1 - Attenuator on, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },
            new BodePlotStep("Channel 2 - Attenuator on, DC coupling", Variables)
            {
                ChannelIndex = 1,
                ChannelsEnabled = [1],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 1,
                Attenuator = true,
                Coupling = ThunderscopeCoupling.DC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new BodePlotStep("Channel 2 - Attenuator on, AC coupling", Variables)
            {
                ChannelIndex = 1,
                ChannelsEnabled = [1],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 1,
                Attenuator = true,
                Coupling = ThunderscopeCoupling.AC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new CombinedSeriesStep("Channel 2 - Attenuator on", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 2 - Attenuator on, DC coupling"},
                    new SeriesReference(){StepName = "Channel 2 - Attenuator on, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },            
            new BodePlotStep("Channel 3 - Attenuator on, DC coupling", Variables)
            {
                ChannelIndex = 2,
                ChannelsEnabled = [2],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 1,
                Attenuator = true,
                Coupling = ThunderscopeCoupling.DC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new BodePlotStep("Channel 3 - Attenuator on, AC coupling", Variables)
            {
                ChannelIndex = 2,
                ChannelsEnabled = [2],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 1,
                Attenuator = true,
                Coupling = ThunderscopeCoupling.AC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new CombinedSeriesStep("Channel 3 - Attenuator on", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 3 - Attenuator on, DC coupling"},
                    new SeriesReference(){StepName = "Channel 3 - Attenuator on, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },            
            new BodePlotStep("Channel 4 - Attenuator on, DC coupling", Variables)
            {
                ChannelIndex = 3,
                ChannelsEnabled = [3],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 1,
                Attenuator = true,
                Coupling = ThunderscopeCoupling.DC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new BodePlotStep("Channel 4 - Attenuator on, AC coupling", Variables)
            {
                ChannelIndex = 3,
                ChannelsEnabled = [3],
                PgaPreampGain = PgaPreampGain.Low,
                PgaLadder = 1,
                Attenuator = true,
                Coupling = ThunderscopeCoupling.AC,
                SampleRateHz = 1_000_000_000,
                MaxFrequency = 10_000_000
            },
            new CombinedSeriesStep("Channel 4 - Attenuator on", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5] 
                },
                ChartSeries = [
                    new SeriesReference(){StepName = "Channel 4 - Attenuator on, DC coupling"},
                    new SeriesReference(){StepName = "Channel 4 - Attenuator on, AC coupling"}
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },            
            new CombinedSeriesStep("Combined - Attenuator on, DC coupling", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5]
                },
                ChartSeries = [
                    new SeriesReference { StepName = "Channel 1 - Attenuator on, DC coupling" },
                    new SeriesReference { StepName = "Channel 2 - Attenuator on, DC coupling" },
                    new SeriesReference { StepName = "Channel 3 - Attenuator on, DC coupling" },
                    new SeriesReference { StepName = "Channel 4 - Attenuator on, DC coupling" }
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },

            new CombinedSeriesStep("Combined - Attenuator on, AC coupling", this)
            {
                ChartTitle = "Overall gain vs. frequency",
                ChartXAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Frequency (Hz)", 
                    Scale = XYChartScaleType.Log10 
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                { 
                    Label = "Gain (dB)", 
                    Scale = XYChartScaleType.Linear, 
                    AdditionalRangeValues = [-0.5, 0.5]
                },
                ChartSeries = [
                    new SeriesReference { StepName = "Channel 1 - Attenuator on, AC coupling" },
                    new SeriesReference { StepName = "Channel 2 - Attenuator on, AC coupling" },
                    new SeriesReference { StepName = "Channel 3 - Attenuator on, AC coupling" },
                    new SeriesReference { StepName = "Channel 4 - Attenuator on, AC coupling" }
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },

            new Step("Cleanup")
            { 
                Action = (CancellationToken cancellationToken) => 
                {
                    Instruments.Instance.Close();
                    SigGens.Instance.Close();
                    return Sequencer.Status.Done;
                }
            },
        ];
    }
}
