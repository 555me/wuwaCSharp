using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAwakeAndLoadEntityConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public List<int> EntityIds { get; set; }

	public bool IsWaitForShow { get; set; }

	public byte NullMask { get; set; }

	public IAwakeAndLoadEntityConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		EntityIds = null;
		IsWaitForShow = false;
		NullMask = 0;
	}
}
