using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IParkourQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public string Config { get; set; }

	public int SplineEntityId { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public byte NullMask { get; set; }

	public IParkourQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Config = null;
		SplineEntityId = 0;
		MatchRoleOption = null;
		NullMask = 0;
	}
}
