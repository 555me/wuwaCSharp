using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEnterDungeonConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TEnterDungeonUnion EnterType { get; set; }

	public IEnterDungeonConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		EnterType = null;
	}
}
