using Aki.UniverseEditor.Interface.Fbs.Component;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestStatisticsCollectT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public IStaticEntitiyMatchT EntitiyMatch { get; set; }

	public bool IsGlobal { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public byte NullMask { get; set; }

	public IQuestStatisticsCollectT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		EntitiyMatch = null;
		IsGlobal = false;
		OnlinePlayerConditionTargetOption = null;
		NullMask = 0;
	}
}
