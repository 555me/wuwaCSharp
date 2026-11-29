using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IReachAreaQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IVectorInfoT Pos { get; set; }

	public int Range { get; set; }

	public int EntityId { get; set; }

	public int RangeEntityId { get; set; }

	public List<int> RangeEntities { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public string EffectPath { get; set; }

	public byte NullMask { get; set; }

	public IReachAreaQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Pos = null;
		Range = 0;
		EntityId = 0;
		RangeEntityId = 0;
		RangeEntities = null;
		MatchRoleOption = null;
		EffectPath = null;
		NullMask = 0;
	}
}
