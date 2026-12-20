using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public static class IQuestStatisticsTypeExtensions
{
	public static IReadOnlyList<object> GetEntityConfigs(this IQuestStatisticsType p)
	{
		if (!(p is IQuestMonsterHealthScore questMonsterHealthScore))
		{
			if (p is IQuestMonsterPoint questMonsterPoint)
			{
				return questMonsterPoint.EntityConfigs;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的EntityConfigs的字段失败");
		}
		return questMonsterHealthScore.EntityConfigs;
	}

	public static IReadOnlyList<object> GetTypeConfigs(this IQuestStatisticsType p)
	{
		if (!(p is IQuestMonsterHealthScore questMonsterHealthScore))
		{
			if (p is IQuestMonsterPoint questMonsterPoint)
			{
				return questMonsterPoint.TypeConfigs;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的TypeConfigs的字段失败");
		}
		return questMonsterHealthScore.TypeConfigs;
	}
}
