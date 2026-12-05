using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAiGearStrategyT
{
	public EAiGearStrategy Type { get; set; }

	public IConditionGroupT Condition { get; set; }

	public IAiGearStrategyT()
	{
		Type = EAiGearStrategy.RenjuStrategy;
		Condition = null;
	}
}
