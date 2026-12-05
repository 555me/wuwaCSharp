using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestStatisticsTypeT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public IQuestStatisticsTypeT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
	}
}
