using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public static class IUiGameExtensions
{
	public static IReadOnlyList<IColorPiece> GetConfig(this IUiGame p)
	{
		if (!(p is ISignalDevice { Config: var config }))
		{
			if (!(p is ISignalDevice2 { Config: var config2 }))
			{
				throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Config的字段失败");
			}
			return config2;
		}
		return config;
	}

	public static IReadOnlyList<object> GetMaxStepRewardRule(this IUiGame p)
	{
		if (!(p is ILifePoint lifePoint))
		{
			if (p is ITraceTracing traceTracing)
			{
				return traceTracing.MaxStepRewardRule;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的MaxStepRewardRule的字段失败");
		}
		return lifePoint.MaxStepRewardRule;
	}
}
