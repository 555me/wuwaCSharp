using System.Collections.Generic;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class MarkItemViewPoolFactory
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, MarkItemViewPoolBase> PoolMap = new Dictionary<string, MarkItemViewPoolBase>();

	private static MarkItemViewPoolBase GetPool(string poolName)
	{
		if (PoolMap.TryGetValue(poolName, out MarkItemViewPoolBase value))
		{
			return value;
		}
		value = new MarkPanelPool();
		PoolMap[poolName] = value;
		return value;
	}

	public static T? Get<T>(string poolName) where T : MarkPanelBase
	{
		return GetPool(poolName).Get<T>();
	}

	public static void Recycle(string poolName, MarkPanelBase poolObj)
	{
		GetPool(poolName).Recycle(poolObj);
	}

	public static void Tick()
	{
		foreach (MarkItemViewPoolBase value in PoolMap.Values)
		{
			value.Tick();
		}
	}

	public static void CollectViews(List<MarkPanelBase> result)
	{
		foreach (MarkItemViewPoolBase value in PoolMap.Values)
		{
			value.CollectViews(result);
		}
	}

	public static void Dispose()
	{
		foreach (MarkItemViewPoolBase value in PoolMap.Values)
		{
			value.Dispose();
		}
		PoolMap.Clear();
	}
}
