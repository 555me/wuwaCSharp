using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public static class IItemFoundationTypeExtensions
{
	public static IReadOnlyList<object> GetMatchingConfigs(this IItemFoundationType p)
	{
		if (!(p is ICategoryMatchingFoundation categoryMatchingFoundation))
		{
			if (p is IThrowAreaFoundation throwAreaFoundation)
			{
				return throwAreaFoundation.MatchingConfigs;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的MatchingConfigs的字段失败");
		}
		return categoryMatchingFoundation.MatchingConfigs;
	}
}
