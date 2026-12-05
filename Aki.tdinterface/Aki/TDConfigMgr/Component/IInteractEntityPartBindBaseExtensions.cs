using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public static class IInteractEntityPartBindBaseExtensions
{
	public static IReadOnlyList<object> GetOptionPoints(this IInteractEntityPartBindBase p)
	{
		if (!(p is IInteractEntityPartPrefabBind interactEntityPartPrefabBind))
		{
			if (p is IInteractEntityPartModelBind interactEntityPartModelBind)
			{
				return interactEntityPartModelBind.OptionPoints;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的OptionPoints的字段失败");
		}
		return interactEntityPartPrefabBind.OptionPoints;
	}
}
