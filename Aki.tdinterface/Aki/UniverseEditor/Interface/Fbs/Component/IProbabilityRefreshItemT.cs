using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProbabilityRefreshItemT
{
	public int Probability { get; set; }

	public int RefreshEntityId { get; set; }

	public IConditionGroupT AdditionalCondition { get; set; }

	public IProbabilityRefreshItemT()
	{
		Probability = 0;
		RefreshEntityId = 0;
		AdditionalCondition = null;
	}
}
