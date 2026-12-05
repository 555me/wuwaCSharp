using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IShowUiConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TShowUiUnion UiType { get; set; }

	public bool KeepUiOpen { get; set; }

	public byte NullMask { get; set; }

	public IShowUiConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		UiType = null;
		KeepUiOpen = false;
		NullMask = 0;
	}
}
