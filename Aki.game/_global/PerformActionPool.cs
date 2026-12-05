using System;
using System.Collections.Generic;

public class PerformActionPool : IStaticVariableResetter
{
	private static Dictionary<EPerformAction, List<PerformActionBase>>? _pool;

	private static Dictionary<EPerformAction, List<PerformActionBase>> Pool => _pool;

	static PerformActionPool()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static IPerformActionBase GetAction(EPerformAction action, int id, IActionParamMap param, BasePerformComponent performComp, EPerformGroup group, Action onFinish, Action<int>? onBeforeExecute = null, Action<int>? onAfterExecute = null)
	{
		PerformActionBase performActionBase = null;
		if (Pool.ContainsKey(action) && Pool[action].Count > 0)
		{
			performActionBase = Pool[action][Pool[action].Count - 1];
			Pool[action].RemoveAt(Pool[action].Count - 1);
		}
		else
		{
			performActionBase = ActionClasses.CreateAction(action);
		}
		performActionBase.Id = id;
		performActionBase.Param = param;
		performActionBase.PerformComp = performComp;
		performActionBase.Group = group;
		performActionBase.OnFinish = onFinish;
		performActionBase.OnBeforeExecute = onBeforeExecute;
		performActionBase.OnAfterExecute = onAfterExecute;
		return performActionBase;
	}

	public static void ReturnAction(IPerformActionBase inAction)
	{
		PerformActionBase performActionBase = inAction as PerformActionBase;
		performActionBase.Reset();
		EPerformAction name = performActionBase.Name;
		if (!Pool.ContainsKey(name))
		{
			Pool[name] = new List<PerformActionBase>();
		}
		Pool[name].Add(performActionBase);
	}

	public static void Clear()
	{
		_pool = new Dictionary<EPerformAction, List<PerformActionBase>>();
	}

	public static void CreateStaticDefaultValue()
	{
		_pool = new Dictionary<EPerformAction, List<PerformActionBase>>();
	}

	public static void ResetStaticDefaultValue()
	{
		_pool = null;
	}
}
