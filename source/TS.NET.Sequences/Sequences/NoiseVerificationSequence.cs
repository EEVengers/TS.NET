using TS.NET.Sequencer;

namespace TS.NET.Sequences;

public class NoiseVerificationSequence : Sequence
{
    public NoiseVerificationVariables Variables { get; private set; }

    public NoiseVerificationSequence(ModalUiContext modalUiContext, NoiseVerificationVariables variables)
    {
        Name = "Noise verification";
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
                Message = "Are all cables disconnected from channels 1-4?",
                Buttons = DialogButtons.YesNo,
                Icon = DialogIcon.Question
            },
            new InitialiseDeviceStep("Initialise device", Variables),
            new LoadCalibrationFromUserCalStep("Load calibration from device", Variables),

            new WarmupStep("Warmup device", Variables, 40 * 60) { Skip = false, AllowSkip = true },

            new AcRmsStep("Channel 1 - AC RMS", 0, 1_000_000_000, Variables){ MinLimit = 0.00000, MaxLimit = 0.00011 },
            new AcRmsStep("Channel 2 - AC RMS", 1, 1_000_000_000, Variables){ MinLimit = 0.00000, MaxLimit = 0.00011 },
            new AcRmsStep("Channel 3 - AC RMS", 2, 1_000_000_000, Variables){ MinLimit = 0.00000, MaxLimit = 0.00011 },
            new AcRmsStep("Channel 4 - AC RMS", 3, 1_000_000_000, Variables){ MinLimit = 0.00000, MaxLimit = 0.00011 },

            new NsdStep("Channel 1 - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0", Variables)
            {
                ChannelIndex = 0,
                Termination = ThunderscopeTermination.FiftyOhm,
                PgaPreampGain = PgaPreampGain.High,
                PgaLadder = 0,
                Bandwidth = ThunderscopeBandwidth.BwFull,
                SampleRateHz = 1_000_000_000,
            },
            new NsdStep("Channel 2 - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0", Variables)
            {
                ChannelIndex = 1,
                Termination = ThunderscopeTermination.FiftyOhm,
                PgaPreampGain = PgaPreampGain.High,
                PgaLadder = 0,
                Bandwidth = ThunderscopeBandwidth.BwFull,
                SampleRateHz = 1_000_000_000,
            },
            new NsdStep("Channel 3 - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0", Variables)
            {
                ChannelIndex = 2,
                Termination = ThunderscopeTermination.FiftyOhm,
                PgaPreampGain = PgaPreampGain.High,
                PgaLadder = 0,
                Bandwidth = ThunderscopeBandwidth.BwFull,
                SampleRateHz = 1_000_000_000,
            },
            new NsdStep("Channel 4 - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0", Variables)
            {
                ChannelIndex = 3,
                Termination = ThunderscopeTermination.FiftyOhm,
                PgaPreampGain = PgaPreampGain.High,
                PgaLadder = 0,
                Bandwidth = ThunderscopeBandwidth.BwFull,
                SampleRateHz = 1_000_000_000,
            },
            new CombinedSeriesStep("Combined - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0", this)
            {
                ChartTitle = "Noise spectral density",
                ChartXAxis = new ResultMetadataXYChartAxis
                {
                    Label = "Frequency (Hz)",
                    Scale = XYChartScaleType.Log10,
                    AdditionalRangeValues = [10e3, 1e9]
                },
                ChartYAxis = new ResultMetadataXYChartAxis
                {
                    Label = "Noise (V/rHz)",
                    Scale = XYChartScaleType.Log10,
                    AdditionalRangeValues = [100e-9, 100e-12],
                },
                ChartSeries = [
                    new SeriesReference { StepName = "Channel 1 - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0" },
                    new SeriesReference { StepName = "Channel 2 - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0" },
                    new SeriesReference { StepName = "Channel 3 - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0" },
                    new SeriesReference { StepName = "Channel 4 - NSD - 50R, 8-bit, 1 GSPS, BW FULL, PGA HG L0" }
                ],
                ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            },

            //new NsdStep("Channel 1 - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0", Variables)
            //{
            //    ChannelIndex = 0,
            //    Termination = ThunderscopeTermination.FiftyOhm,
            //    PgaPreampGain = PgaPreampGain.High,
            //    PgaLadder = 0,
            //    Bandwidth = ThunderscopeBandwidth.Bw200M,
            //    SampleRateHz = 1_000_000_000,
            //},
            //new NsdStep("Channel 2 - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0", Variables)
            //{
            //    ChannelIndex = 1,
            //    Termination = ThunderscopeTermination.FiftyOhm,
            //    PgaPreampGain = PgaPreampGain.High,
            //    PgaLadder = 0,
            //    Bandwidth = ThunderscopeBandwidth.Bw200M,
            //    SampleRateHz = 1_000_000_000,
            //},
            //new NsdStep("Channel 3 - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0", Variables)
            //{
            //    ChannelIndex = 2,
            //    Termination = ThunderscopeTermination.FiftyOhm,
            //    PgaPreampGain = PgaPreampGain.High,
            //    PgaLadder = 0,
            //    Bandwidth = ThunderscopeBandwidth.Bw200M,
            //    SampleRateHz = 1_000_000_000,
            //},
            //new NsdStep("Channel 4 - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0", Variables)
            //{
            //    ChannelIndex = 3,
            //    Termination = ThunderscopeTermination.FiftyOhm,
            //    PgaPreampGain = PgaPreampGain.High,
            //    PgaLadder = 0,
            //    Bandwidth = ThunderscopeBandwidth.Bw200M,
            //    SampleRateHz = 1_000_000_000,
            //},
            //new CombinedSeriesStep("Combined - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0", this)
            //{
            //    ChartTitle = "Noise spectral density",
            //    ChartXAxis = new ResultMetadataXYChartAxis
            //    {
            //        Label = "Frequency (Hz)",
            //        Scale = XYChartScaleType.Log10,
            //        AdditionalRangeValues = [10e3, 1e9]
            //    },
            //    ChartYAxis = new ResultMetadataXYChartAxis
            //    {
            //        Label = "Noise (V/rHz)",
            //        Scale = XYChartScaleType.Log10,
            //        AdditionalRangeValues = [100e-9, 100e-12],
            //    },
            //    ChartSeries = [
            //        new SeriesReference { StepName = "Channel 1 - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0" },
            //        new SeriesReference { StepName = "Channel 2 - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0" },
            //        new SeriesReference { StepName = "Channel 3 - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0" },
            //        new SeriesReference { StepName = "Channel 4 - NSD - 50R, 8-bit, 1 GSPS, BW 200M, PGA HG L0" }
            //    ],
            //    ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            //},

            //new NsdStep("Channel 1 - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0", Variables)
            //{
            //    ChannelIndex = 0,
            //    Termination = ThunderscopeTermination.FiftyOhm,
            //    PgaPreampGain = PgaPreampGain.High,
            //    PgaLadder = 0,
            //    Bandwidth = ThunderscopeBandwidth.Bw20M,
            //    SampleRateHz = 1_000_000_000,
            //},
            //new NsdStep("Channel 2 - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0", Variables)
            //{
            //    ChannelIndex = 1,
            //    Termination = ThunderscopeTermination.FiftyOhm,
            //    PgaPreampGain = PgaPreampGain.High,
            //    PgaLadder = 0,
            //    Bandwidth = ThunderscopeBandwidth.Bw20M,
            //    SampleRateHz = 1_000_000_000,
            //},
            //new NsdStep("Channel 3 - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0", Variables)
            //{
            //    ChannelIndex = 2,
            //    Termination = ThunderscopeTermination.FiftyOhm,
            //    PgaPreampGain = PgaPreampGain.High,
            //    PgaLadder = 0,
            //    Bandwidth = ThunderscopeBandwidth.Bw20M,
            //    SampleRateHz = 1_000_000_000,
            //},
            //new NsdStep("Channel 4 - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0", Variables)
            //{
            //    ChannelIndex = 3,
            //    Termination = ThunderscopeTermination.FiftyOhm,
            //    PgaPreampGain = PgaPreampGain.High,
            //    PgaLadder = 0,
            //    Bandwidth = ThunderscopeBandwidth.Bw20M,
            //    SampleRateHz = 1_000_000_000,
            //},
            //new CombinedSeriesStep("Combined - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0", this)
            //{
            //    ChartTitle = "Noise spectral density",
            //    ChartXAxis = new ResultMetadataXYChartAxis
            //    {
            //        Label = "Frequency (Hz)",
            //        Scale = XYChartScaleType.Log10,
            //        AdditionalRangeValues = [10e3, 1e9]
            //    },
            //    ChartYAxis = new ResultMetadataXYChartAxis
            //    {
            //        Label = "Noise (V/rHz)",
            //        Scale = XYChartScaleType.Log10,
            //        AdditionalRangeValues = [100e-9, 100e-12],
            //    },
            //    ChartSeries = [
            //        new SeriesReference { StepName = "Channel 1 - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0" },
            //        new SeriesReference { StepName = "Channel 2 - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0" },
            //        new SeriesReference { StepName = "Channel 3 - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0" },
            //        new SeriesReference { StepName = "Channel 4 - NSD - 50R, 8-bit, 1 GSPS, BW 20M, PGA HG L0" }
            //    ],
            //    ChartLegendLocation = ResultMetadataXYChartLegendLocation.BottomLeft,
            //},

            new Step("Cleanup"){ Action = (CancellationToken cancellationToken) => {
                Instruments.Instance.Close();
                return Sequencer.Status.Done;
            }},
        ];
    }
}
