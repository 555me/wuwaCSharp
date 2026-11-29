namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcExitIntervalBaseT
{
	public EPasserbyNpcExitIntervalType Type { get; set; }

	public IPasserbyNpcExitIntervalBaseT()
	{
		Type = EPasserbyNpcExitIntervalType.PerNpcRandom;
	}
}
