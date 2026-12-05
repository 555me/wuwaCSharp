using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestPlayerHitStatisticsT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public TQuestPlayerHitStatisticsUnion Config { get; set; }

	public IQuestPlayerHitStatisticsT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		Config = null;
	}
}
