using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRaceStrategyT
{
	public EAiGearStrategy Type { get; set; }

	public IConditionGroupT Condition { get; set; }

	public int SplineEntityId { get; set; }

	public string CommonConfig { get; set; }

	public IRaceStrategyT()
	{
		Type = EAiGearStrategy.RenjuStrategy;
		Condition = null;
		SplineEntityId = 0;
		CommonConfig = null;
	}
}
