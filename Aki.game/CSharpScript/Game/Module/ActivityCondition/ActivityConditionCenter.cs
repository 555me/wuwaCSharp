using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.ActivityCondition;

public class ActivityConditionCenter : Singleton
{
	private readonly Dictionary<EActivityConditionType, Func<ActivityConditionBase>> ConditionFactories = new Dictionary<EActivityConditionType, Func<ActivityConditionBase>>();

	private readonly Lru<EActivityConditionType, ActivityConditionBase> ConditionPool;

	private readonly Pool<ConditionParams> ConditionParamsPool;

	private readonly HashSet<int> GmForcedIds = new HashSet<int>();

	private readonly Dictionary<long, ActivityConditionBase> ConditionMap = new Dictionary<long, ActivityConditionBase>();

	private bool ClearingAll;

	private static ActivityConditionCenter? _instance;

	public static ActivityConditionCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ActivityConditionCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public ActivityConditionCenter()
	{
		ConditionPool = new Lru<EActivityConditionType, ActivityConditionBase>(100, (Func<EActivityConditionType, ActivityConditionBase>)CreateConditionInstance, (Action<ActivityConditionBase>)OnConditionEvicted);
		ConditionParamsPool = new Pool<ConditionParams>(32, (Func<ConditionParams>)(() => new ConditionParams()), (Action<ConditionParams>)((ConditionParams conditionParams) =>
		{
			conditionParams.Clear();
		}));
	}

	public void RegisterFactory(EActivityConditionType type, Func<ActivityConditionBase> factory)
	{
		if (type == EActivityConditionType.None)
		{
			Log.Instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] RegisterFactory 参数非法", new ReadOnlySpan<(string, object)>(("type", (object)type)));
		}
		else
		{
			ConditionFactories[type] = factory;
		}
	}

	public void ClearIdlePools()
	{
		ConditionPool.Clear();
		ConditionParamsPool.Clear();
	}

	internal void ClearAll()
	{
		if (ClearingAll)
		{
			return;
		}
		ClearingAll = true;
		try
		{
			foreach (long item in new List<long>(ConditionMap.Keys))
			{
				Unregister(item);
			}
			ClearIdlePools();
			GmForcedIds.Clear();
			ConditionFactories.Clear();
		}
		finally
		{
			ClearingAll = false;
		}
	}

	internal ActivityConditionBase? CreateGroup(int groupId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Nullable val = ActivityConditionConfig.Instance?.GetConditionGroupConfig(groupId);
			if (!val.HasValue)
			{
				return null;
			}
			return CreateGroup(groupId, val.Value);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 创建条件组异常，已回滚子条件", ex, new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
			return null;
		}
	}

	internal void Release(ActivityConditionBase? condition)
	{
		if (condition == null)
		{
			return;
		}
		if (condition is ActivityConditionGroup)
		{
			condition.Clear();
			return;
		}
		EActivityConditionState state = condition.State;
		if (!condition.Clear() || state == EActivityConditionState.Faulted)
		{
			if (state != EActivityConditionState.Idle)
			{
				ConditionPool.RemoveExternal(condition);
			}
		}
		else
		{
			ReturnToPool(condition);
		}
	}

	internal ActivityConditionBase? GetOrCreateCondition(int conditionId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Nullable val = ActivityConditionConfig.Instance?.GetConditionConfig(conditionId);
			if (!val.HasValue)
			{
				return null;
			}
			ActivityCondition value = val.Value;
			int type = value.Type;
			if (type == 0 || !Enum.IsDefined(typeof(EActivityConditionType), type))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("conditionId", conditionId);
				buffer[1] = ("rawType", type);
				instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 条件类型非法，检查类型表 Id 是否与 EActivityConditionType 对齐", (ReadOnlySpan<(string, object)>)buffer);
				return null;
			}
			return GetOrCreateCondition(conditionId, (EActivityConditionType)type, val.Value);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 创建条件异常", ex, new ReadOnlySpan<(string, object)>(("conditionId", (object)conditionId)));
			return null;
		}
	}

	private ActivityConditionBase? GetOrCreateCondition(int conditionId, EActivityConditionType type, ActivityCondition config)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ConditionParams conditionParams = ConditionParamsPool.Get() ?? ConditionParamsPool.Create();
		if (conditionParams == null)
		{
			return null;
		}
		try
		{
			conditionParams.Initialize(config);
			ActivityConditionBase activityConditionBase = ConditionPool.Get(type) ?? ConditionPool.Create(type);
			if (activityConditionBase == null)
			{
				return null;
			}
			if (activityConditionBase.Initialize(conditionId, conditionParams))
			{
				return activityConditionBase;
			}
			ReturnToPool(activityConditionBase);
			return null;
		}
		finally
		{
			conditionParams.Clear();
			ConditionParamsPool.Put(conditionParams);
		}
	}

	private ActivityConditionGroup? CreateGroup(int groupId, ActivityConditionGroup config)
	{
		IReadOnlyList<int> groupIdArray = config.GetGroupIdArray();
		if (groupIdArray.Count == 0)
		{
			Log.Instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 条件组没有子条件", new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
			return null;
		}
		EActivityConditionLogic logic = (EActivityConditionLogic)config.Logic;
		if (logic != EActivityConditionLogic.And && logic != EActivityConditionLogic.Or)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("groupId", groupId);
			buffer[1] = ("logic", logic);
			instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 条件组逻辑类型非法", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		ActivityConditionGroup activityConditionGroup = new ActivityConditionGroup();
		List<ActivityConditionBase> list = new List<ActivityConditionBase>(groupIdArray.Count);
		bool flag = false;
		try
		{
			foreach (int item in groupIdArray)
			{
				ActivityConditionBase orCreateCondition = GetOrCreateCondition(item);
				if (orCreateCondition == null)
				{
					return null;
				}
				list.Add(orCreateCondition);
			}
			flag = activityConditionGroup.Initialize(groupId, logic, list);
			if (!flag)
			{
				return null;
			}
			return activityConditionGroup;
		}
		finally
		{
			if (!flag)
			{
				for (int num = list.Count - 1; num >= 0; num--)
				{
					Release(list[num]);
				}
				list.Clear();
			}
		}
	}

	public long RegisterCondition(int conditionId, Action callback, Func<ActivityConditionBase, bool>? prepareCondition = null)
	{
		if (ClearingAll)
		{
			return 0L;
		}
		ActivityConditionBase orCreateCondition = GetOrCreateCondition(conditionId);
		return Register(orCreateCondition, callback, prepareCondition);
	}

	public long RegisterGroup(int groupId, Action callback)
	{
		if (ClearingAll || callback == null)
		{
			return 0L;
		}
		ActivityConditionBase condition = CreateGroup(groupId);
		return Register(condition, callback);
	}

	private long Register(ActivityConditionBase? condition, Action callback, Func<ActivityConditionBase, bool>? prepareCondition = null)
	{
		if (condition == null)
		{
			return 0L;
		}
		bool flag = false;
		try
		{
			if ((prepareCondition != null && !prepareCondition(condition)) || ClearingAll)
			{
				return 0L;
			}
			bool flag2 = condition.Check();
			if (condition.State == EActivityConditionState.Faulted)
			{
				return 0L;
			}
			if (flag2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("conditionId", condition.ConditionId);
				buffer[1] = ("conditionType", condition.GetType().Name);
				instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 注册失败：Condition 已达成，业务应先检查条件，仅对未达成条件注册监听", (ReadOnlySpan<(string, object)>)buffer);
				return 0L;
			}
			if (condition.State != EActivityConditionState.Active || !condition.CanListen)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("conditionId", condition.ConditionId);
				buffer2[1] = ("state", condition.State);
				instance2.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 注册失败：Condition 不支持事件监听", (ReadOnlySpan<(string, object)>)buffer2);
				return 0L;
			}
			if (!condition.SetFinishCallback(callback))
			{
				return 0L;
			}
			ConditionMap.Add(condition.UniqueId, condition);
			flag = true;
			return condition.UniqueId;
		}
		finally
		{
			if (!flag)
			{
				Release(condition);
			}
		}
	}

	public bool TryGetCondition(long uniqueId, out ActivityConditionBase condition)
	{
		return ConditionMap.TryGetValue(uniqueId, out condition);
	}

	public void Unregister(long uniqueId)
	{
		if (ConditionMap.Remove(uniqueId, out ActivityConditionBase value))
		{
			Release(value);
		}
	}

	public bool CheckCondition(int conditionId, Func<ActivityConditionBase, bool>? prepareCondition = null)
	{
		if (IsGmForced(conditionId))
		{
			return true;
		}
		return CheckAndRelease(GetOrCreateCondition(conditionId), prepareCondition);
	}

	public bool CheckGroup(int groupId)
	{
		if (IsGmForced(groupId))
		{
			return true;
		}
		return CheckAndRelease(CreateGroup(groupId));
	}

	public bool TryGetConditionTarget(int conditionId, out int target)
	{
		target = 1;
		if (conditionId == 0)
		{
			return true;
		}
		ActivityConditionBase orCreateCondition = GetOrCreateCondition(conditionId);
		if (orCreateCondition == null)
		{
			return false;
		}
		try
		{
			target = GetConditionTarget(orCreateCondition);
			return true;
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("conditionId", conditionId);
			buffer[1] = ("conditionType", orCreateCondition.GetType().Name);
			instance.ErrorWithStack((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 读取条件目标进度异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		finally
		{
			Release(orCreateCondition);
		}
	}

	public int GetConditionTarget(ActivityConditionBase condition)
	{
		if (!(condition is ActivityConditionProgressBase activityConditionProgressBase))
		{
			return 1;
		}
		return activityConditionProgressBase.GetTarget();
	}

	public int GetConditionCurrent(ActivityConditionBase condition)
	{
		if (!(condition is ActivityConditionProgressBase activityConditionProgressBase))
		{
			return Check(condition) ? 1 : 0;
		}
		return activityConditionProgressBase.GetCurrent();
	}

	public bool Check(ActivityConditionBase condition)
	{
		bool result = condition.Check();
		if (condition.State == EActivityConditionState.Faulted)
		{
			Unregister(condition.UniqueId);
		}
		return result;
	}

	public bool TryGetGroupConditionIds(int groupId, out IReadOnlyList<int> conditionIds)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityConditionConfig.Instance?.GetConditionGroupConfig(groupId);
		if (!val.HasValue)
		{
			conditionIds = Array.Empty<int>();
			return false;
		}
		ActivityConditionGroup value = val.Value;
		conditionIds = value.GetGroupIdArray();
		return true;
	}

	private bool CheckAndRelease(ActivityConditionBase? condition, Func<ActivityConditionBase, bool>? prepareCondition = null)
	{
		if (condition == null)
		{
			return false;
		}
		try
		{
			if (prepareCondition != null && !prepareCondition(condition))
			{
				return false;
			}
			return Check(condition);
		}
		finally
		{
			Release(condition);
		}
	}

	private ActivityConditionBase CreateConditionInstance(EActivityConditionType type)
	{
		if (!ConditionFactories.TryGetValue(type, out Func<ActivityConditionBase> value))
		{
			Log.Instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 条件类型未注册工厂", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return null;
		}
		ActivityConditionBase activityConditionBase = value();
		if (activityConditionBase is ActivityConditionGroup)
		{
			Log.Instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 工厂创建的 Condition 类型非法", new ReadOnlySpan<(string, object)>(("conditionType", (object)type)));
			return null;
		}
		return activityConditionBase;
	}

	private void ReturnToPool(ActivityConditionBase condition)
	{
		if (condition.State != EActivityConditionState.Idle)
		{
			ConditionPool.RemoveExternal(condition);
			return;
		}
		bool flag = ConditionPool.Size >= ConditionPool.Capacity;
		if (!ConditionPool.Put(condition))
		{
			ConditionPool.RemoveExternal(condition);
		}
		else if (flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("capacity", ConditionPool.Capacity);
			buffer[1] = ("conditionType", condition.GetType().Name);
			instance.Warn((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] Condition 空闲池达到容量上限，淘汰最久未使用实例", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private static void OnConditionEvicted(ActivityConditionBase condition)
	{
		if (condition.State != EActivityConditionState.Idle)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("conditionType", condition.GetType().Name);
			buffer[1] = ("state", condition.State);
			instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 淘汰了非 Idle Condition", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void GmRecheckAll()
	{
		foreach (long item in new List<long>(ConditionMap.Keys))
		{
			if (ConditionMap.TryGetValue(item, out ActivityConditionBase value))
			{
				value.Recheck();
			}
		}
	}

	public void GmForceSatisfy(int id)
	{
		GmForcedIds.Add(id);
		GmRecheckAll();
	}

	public void GmClearForced()
	{
		GmForcedIds.Clear();
		GmRecheckAll();
	}

	public IReadOnlyCollection<int> GetGmForcedIds()
	{
		return GmForcedIds;
	}

	internal bool IsGmForced(int id)
	{
		return GmForcedIds.Contains(id);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ActivityConditionCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ActivityConditionCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
