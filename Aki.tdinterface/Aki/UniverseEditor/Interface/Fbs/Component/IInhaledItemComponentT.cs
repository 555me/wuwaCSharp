namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhaledItemComponentT
{
	public bool Disabled { get; set; }

	public int InhaledStrength { get; set; }

	public int InhaledInterruptionRecoveryTime { get; set; }

	public IInhaledPerformanceT InhaledPerformance { get; set; }

	public TInhaledPerResultTypeUnion InhaledPerResult { get; set; }

	public byte NullMask { get; set; }

	public IInhaledItemComponentT()
	{
		Disabled = false;
		InhaledStrength = 0;
		InhaledInterruptionRecoveryTime = 0;
		InhaledPerformance = null;
		InhaledPerResult = null;
		NullMask = 0;
	}
}
