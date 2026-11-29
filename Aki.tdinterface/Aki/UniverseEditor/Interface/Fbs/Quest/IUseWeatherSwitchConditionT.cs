using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseWeatherSwitchConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TUseWeatherSwitchConditionUnion CheckType { get; set; }

	public IUseWeatherSwitchConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		CheckType = null;
	}
}
