using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestStatistics
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestStatistics? FbInstance;

	protected IQuestStatistics_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ICommonCalculateVar>? _CalculationOnTriggeringStatisticsCache;

	private bool _CalculationOnTriggeringStatisticsInited;

	public virtual List<IQuestStatisticsType> StatisticsConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StatisticsConfig;
			}
			return PocoInterface?.StatisticsConfig;
		}
		set
		{
			GetOrCreatePoco().StatisticsConfig = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ICommonCalculateVar>? CalculationOnTriggeringStatistics
	{
		get
		{
			if (_CalculationOnTriggeringStatisticsInited)
			{
				return _CalculationOnTriggeringStatisticsCache;
			}
			_CalculationOnTriggeringStatisticsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ICommonCalculateVar> calculationOnTriggeringStatistics = FbInstance.CalculationOnTriggeringStatistics;
				if (calculationOnTriggeringStatistics != null)
				{
					_CalculationOnTriggeringStatisticsCache = new List<Aki.TDConfigMgr.Action.ICommonCalculateVar>(calculationOnTriggeringStatistics.Count);
					for (int i = 0; i < calculationOnTriggeringStatistics.Count; i++)
					{
						_CalculationOnTriggeringStatisticsCache.Add(Aki.TDConfigMgr.Action.ICommonCalculateVar.Create(calculationOnTriggeringStatistics[i]));
					}
				}
			}
			else
			{
				_CalculationOnTriggeringStatisticsCache = PocoInterface?.CalculationOnTriggeringStatistics;
			}
			return _CalculationOnTriggeringStatisticsCache;
		}
		set
		{
			GetOrCreatePoco().CalculationOnTriggeringStatistics = value;
			_CalculationOnTriggeringStatisticsInited = false;
		}
	}

	private IQuestStatistics_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestStatistics 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestStatistics_SetValue());
	}

	public static IQuestStatistics Create(Aki.TDConfigMgr.Quest.Fb.IQuestStatistics? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestStatistics
		{
			FbInstance = instance
		};
	}

	public static IQuestStatistics CreateFromSetValue(IQuestStatistics_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestStatistics
		{
			PocoInterface = value
		};
	}

	public IQuestStatistics_SetValue ToSetValue()
	{
		return new IQuestStatistics_SetValue
		{
			StatisticsConfig = StatisticsConfig,
			CalculationOnTriggeringStatistics = CalculationOnTriggeringStatistics
		};
	}
}
