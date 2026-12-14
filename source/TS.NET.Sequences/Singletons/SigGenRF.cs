using System.Buffers.Binary;
using System.Text;
using TS.NET.Sequencer;

namespace TS.NET.Sequences;

public class SigGenRF
{

    private static readonly Lazy<SigGenRF> lazy = new(() => new SigGenRF());
    public static SigGenRF Instance { get { return lazy.Value; } }
    private SigGenRF() { }

    private TcpScpiConnection? sigGenRF;
    private TcpScpiConnection? mux;
    public void Initialise(string? sigGenRFHost, string? muxHost)
    {
        if (string.IsNullOrWhiteSpace(sigGenRFHost))
            throw new ArgumentException();
        if (string.IsNullOrWhiteSpace(muxHost))
            throw new ArgumentException();

        sigGenRF = new TcpScpiConnection();
        sigGenRF.Open(sigGenRFHost, 5025);
        Logger.Instance.Log(LogLevel.Debug, "SCPI connection to signal generator #1 opened.");
        sigGenRF.WriteLine("*IDN?");
        var sigGenRFIdn = sigGenRF.ReadLine();
        Logger.Instance.Log(LogLevel.Debug, $"*IDN: {sigGenRFIdn}");
        if (!sigGenRFIdn.StartsWith("Agilent Technologies, N51", StringComparison.OrdinalIgnoreCase))
            throw new ApplicationException("Incorrect response from *IDN?");

        mux = new TcpScpiConnection();
        mux.Open(muxHost, 5025);
    }

    public void Close()
    {
        sigGenRF?.Close();
        mux?.Close();
    }

    public void SetMxgParameterFrequency(int channelIndex, uint frequencyHz)
    {
        if (this.sigGenRF == null || this.mux == null)
            throw new NullReferenceException();
        
        if (channelIndex == -1)
            mux.WriteLine("ALLCH,NC");
        else 
            mux.WriteLine("CH" + (channelIndex+1).ToString() + ",GPSDO2");
        
        sigGenRF.WriteLine($":SOUR:FREQ:CW {frequencyHz}");
        MxgWaitForCompletion(sigGenRF);
    }

    private void MxgWaitForCompletion(TcpScpiConnection sigGenRF)
    {
        sigGenRF.WriteLine("*OPC?");
        var response = sigGenRF.ReadLine();
        if (response.Trim() != "1")
            throw new TestbenchException("Signal generator did not return correct response to *OPC?");
    }

}
