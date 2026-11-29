namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAiGearStrategyComponentT
{
	public bool Disabled { get; set; }

	public TAiGearStrategyUnion StrategyType { get; set; }

	public byte NullMask { get; set; }

	public IAiGearStrategyComponentT()
	{
		Disabled = false;
		StrategyType = null;
		NullMask = 0;
	}
}
