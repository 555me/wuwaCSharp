using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestMonsterRemainingHealthT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public int EntityId { get; set; }

	public bool IsStatisticsAdd { get; set; }

	public IQuestMonsterRemainingHealthT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		EntityId = 0;
		IsStatisticsAdd = false;
	}
}
