using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IProgramSpecialProcessT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public ILowMemorySceneSwitchT SpecialProcess { get; set; }

	public IProgramSpecialProcessT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		SpecialProcess = null;
	}
}
