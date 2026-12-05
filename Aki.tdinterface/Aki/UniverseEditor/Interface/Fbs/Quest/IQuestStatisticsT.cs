using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestStatisticsT
{
	public List<TQuestStatisticsUnion> StatisticsConfig { get; set; }

	public List<ICommonCalculateVarT> CalculationOnTriggeringStatistics { get; set; }

	public byte NullMask { get; set; }

	public IQuestStatisticsT()
	{
		StatisticsConfig = null;
		CalculationOnTriggeringStatistics = null;
		NullMask = 0;
	}
}
