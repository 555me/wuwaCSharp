namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcPerNpcRandomExitIntervalT
{
	public EPasserbyNpcExitIntervalType Type { get; set; }

	public IPasserbyNpcNearSplineStartFirstExitOrderT MoveOrder { get; set; }

	public float MaxInterval { get; set; }

	public float MinInterval { get; set; }

	public IPasserbyNpcPerNpcRandomExitIntervalT()
	{
		Type = EPasserbyNpcExitIntervalType.PerNpcRandom;
		MoveOrder = null;
		MaxInterval = 0f;
		MinInterval = 0f;
	}
}
