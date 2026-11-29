using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class IQuestStatistics_SetValue
{
	public List<IQuestStatisticsType> StatisticsConfig;

	public List<ICommonCalculateVar>? CalculationOnTriggeringStatistics;
}
