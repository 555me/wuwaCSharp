using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public static class IExecBattleActionTypeExtensions
{
	public static IReadOnlyList<object> GetConfigs(this IExecBattleActionType p)
	{
		if (!(p is ISendBattleEvents sendBattleEvents))
		{
			if (!(p is ISendBattleEventsForMonsterSummon sendBattleEventsForMonsterSummon))
			{
				if (p is ISetBattleTags setBattleTags)
				{
					return setBattleTags.Configs;
				}
				throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Configs的字段失败");
			}
			return sendBattleEventsForMonsterSummon.Configs;
		}
		return sendBattleEvents.Configs;
	}
}
