using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestStatistics
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestStatistics Instance;

	private List<Aki.TDConfigMgr.Quest.IQuestStatisticsType> _StatisticsConfigCache;

	private bool _StatisticsConfigInited;

	private List<ICommonCalculateVar>? _CalculationOnTriggeringStatisticsCache;

	private bool _CalculationOnTriggeringStatisticsInited;

	public virtual List<Aki.TDConfigMgr.Quest.IQuestStatisticsType> StatisticsConfig
	{
		get
		{
			if (_StatisticsConfigInited)
			{
				return _StatisticsConfigCache;
			}
			_StatisticsConfigInited = true;
			_StatisticsConfigCache = QuestReadHelper.ReadIQuestStatistics_StatisticsConfig(Instance);
			return _StatisticsConfigCache;
		}
	}

	public virtual List<ICommonCalculateVar>? CalculationOnTriggeringStatistics
	{
		get
		{
			if (_CalculationOnTriggeringStatisticsInited)
			{
				return _CalculationOnTriggeringStatisticsCache;
			}
			_CalculationOnTriggeringStatisticsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int calculationOnTriggeringStatisticsLength = Instance.CalculationOnTriggeringStatisticsLength;
			_CalculationOnTriggeringStatisticsCache = new List<ICommonCalculateVar>(calculationOnTriggeringStatisticsLength);
			for (int i = 0; i < calculationOnTriggeringStatisticsLength; i++)
			{
				_CalculationOnTriggeringStatisticsCache.Add(ICommonCalculateVar.Create(Instance.CalculationOnTriggeringStatistics(i)));
			}
			return _CalculationOnTriggeringStatisticsCache;
		}
	}

	public static IQuestStatistics Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestStatistics? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestStatistics
		{
			Instance = instance.Value
		};
	}
}
