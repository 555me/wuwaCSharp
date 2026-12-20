using System.Collections.Generic;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class MarkItemViewPoolFactory
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EMapType, Dictionary<EMarkItemViewType, MarkItemViewPoolBase>> PoolMap = new Dictionary<EMapType, Dictionary<EMarkItemViewType, MarkItemViewPoolBase>>();

	private static MarkItemViewPoolBase GetPool(EMapType mapType, EMarkItemViewType viewType)
	{
		if (!PoolMap.TryGetValue(mapType, out Dictionary<EMarkItemViewType, MarkItemViewPoolBase> value))
		{
			value = new Dictionary<EMarkItemViewType, MarkItemViewPoolBase>();
			PoolMap[mapType] = value;
		}
		if (!value.TryGetValue(viewType, out var value2))
		{
			value2 = (value[viewType] = new MarkPanelPool());
		}
		return value2;
	}

	public static T? Get<T>(EMapType mapType, EMarkItemViewType viewType) where T : MarkPanelBase
	{
		return GetPool(mapType, viewType).Get<T>();
	}

	public static void Recycle(EMapType mapType, EMarkItemViewType viewType, MarkPanelBase poolObj)
	{
		GetPool(mapType, viewType).Recycle(poolObj);
	}

	public static void Tick(EMapType mapType)
	{
		if (!PoolMap.TryGetValue(mapType, out Dictionary<EMarkItemViewType, MarkItemViewPoolBase> value))
		{
			return;
		}
		foreach (MarkItemViewPoolBase value2 in value.Values)
		{
			value2.Tick();
		}
	}

	public static void CollectViews(EMapType mapType, List<MarkPanelBase> result)
	{
		if (!PoolMap.TryGetValue(mapType, out Dictionary<EMarkItemViewType, MarkItemViewPoolBase> value))
		{
			return;
		}
		foreach (MarkItemViewPoolBase value2 in value.Values)
		{
			value2.CollectViews(result);
		}
	}

	public static void Dispose(EMapType mapType)
	{
		if (!PoolMap.Remove(mapType, out Dictionary<EMarkItemViewType, MarkItemViewPoolBase> value))
		{
			return;
		}
		foreach (MarkItemViewPoolBase value2 in value.Values)
		{
			value2.Dispose();
		}
	}
}
