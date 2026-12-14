using TS.NET.Sequencer;

namespace TS.NET.Sequences;

public class InitialiseSigGenRFStep : Step
{
    public InitialiseSigGenRFStep(string name, FactoryVariables variables) : base(name)
    {
        Action = (CancellationToken cancellationToken) =>
        {
            SigGenRF.Instance.Initialise(variables.SigGen1Host, variables.SigGen2Host);
            Logger.Instance.Log(LogLevel.Information, Index, Status.Done, $"Instruments initialised");
            return Status.Done;
        };
    }
}
