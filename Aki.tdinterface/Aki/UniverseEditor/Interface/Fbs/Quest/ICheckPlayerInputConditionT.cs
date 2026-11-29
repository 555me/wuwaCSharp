using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckPlayerInputConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public ICheckPlayerPressButtonT CheckInput { get; set; }

	public ICheckPlayerInputConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		CheckInput = null;
	}
}
