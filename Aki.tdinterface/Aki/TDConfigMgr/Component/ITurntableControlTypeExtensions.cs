using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public static class ITurntableControlTypeExtensions
{
	public static IReadOnlyList<object> GetItemConfig(this ITurntableControlType p)
	{
		if (!(p is IFreeAngleTurntable freeAngleTurntable))
		{
			if (p is IFixedAngleTurntable fixedAngleTurntable)
			{
				return fixedAngleTurntable.ItemConfig;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的ItemConfig的字段失败");
		}
		return freeAngleTurntable.ItemConfig;
	}
}
