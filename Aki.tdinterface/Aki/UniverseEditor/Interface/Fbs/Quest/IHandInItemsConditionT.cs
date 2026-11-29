using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IHandInItemsConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IHandInItemsT HandInItems { get; set; }

	public List<TItemVariableUnion> ItemVars { get; set; }

	public IAddInteractOptionT AddOption { get; set; }

	public byte NullMask { get; set; }

	public IHandInItemsConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		HandInItems = null;
		ItemVars = null;
		AddOption = null;
		NullMask = 0;
	}
}
