using System;
using System.Collections.Generic;

public class ExtraEffectManager
{
	public Dictionary<int, List<BuffEffect>> EffectHolder = new Dictionary<int, List<BuffEffect>>();

	private readonly Dictionary<Type, List<BuffEffect>> EffectsByType = new Dictionary<Type, List<BuffEffect>>();

	protected readonly BaseBuffComponent BuffComponent;

	public HashSet<int> ActivatedHandles = new HashSet<int>();

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<(Type, EExtraEffectId), bool> MatchIdCache = new Dictionary<(Type, EExtraEffectId), bool>();

	public ExtraEffectManager(BaseBuffComponent buffComponent)
	{
		BuffComponent = buffComponent;
	}

	public void OnBuffAdded(ActiveBuffInternal buff)
	{
		if (CheckBuffEffectExistence(buff))
		{
			if (buff?.Config == null)
			{
				CombatLog instance = CombatLog.Instance;
				BaseBuffComponent buffComponent = BuffComponent;
				Entity entity = ((buffComponent != null) ? ((EntityComponent)buffComponent).Entity : null);
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("buffId", buff?.Id);
				buffer[1] = ("handle", buff?.Handle);
				buffer[2] = ("持有者", buff?.GetOwnerDebugName());
				instance.Error(CombatLog.EDebugModule.Buff, entity, "正在添加的buff额外效果未加载对应的buffRef", buffer);
			}
			else if (buff.IsActive())
			{
				CreateBuffEffects(buff);
			}
		}
	}

	public void OnBuffRemoved(ActiveBuffInternal buff, bool isPrematureRemoval)
	{
		int handle = buff.Handle;
		if (CheckBuffEffectExistence(buff) && buff.IsActive())
		{
			RemoveBuffEffects(handle, isPrematureRemoval);
		}
	}

	public void OnStackIncreased(ActiveBuffInternal buff, int newCount, int oldCount, long? instigatorId)
	{
		if (!CheckBuffEffectExistence(buff))
		{
			return;
		}
		foreach (BuffEffect item in GetEffectsByHandle(buff.Handle))
		{
			item.OnStackIncreased(newCount, oldCount, instigatorId);
		}
	}

	public void OnStackDecreased(ActiveBuffInternal buff, int newCount, int oldCount, bool bPremature)
	{
		if (!CheckBuffEffectExistence(buff))
		{
			return;
		}
		foreach (BuffEffect item in GetEffectsByHandle(buff.Handle))
		{
			item.OnStackDecreased(newCount, oldCount, bPremature);
		}
	}

	public void OnBuffStackOverflow(ActiveBuffInternal buff, int oldStack, int newStack, int stackLimitMax)
	{
		ExtraEffectParameters[] effectInfos = buff.Config.EffectInfos;
		for (int i = 0; i < effectInfos.Length; i++)
		{
			effectInfos[i].ExecutionEffect?.OnBuffStackOverflow(buff, oldStack, newStack, stackLimitMax);
		}
		if (!CheckBuffEffectExistence(buff))
		{
			return;
		}
		foreach (BuffEffect item in GetEffectsByHandle(buff.Handle))
		{
			item.OnBuffStackOverflow(buff, oldStack, newStack, stackLimitMax);
		}
	}

	public void OnBuffInhibitedChanged(ActiveBuffInternal buff, bool isInhibited)
	{
		int handle = buff.Handle;
		if (CheckBuffEffectExistence(buff))
		{
			if (!isInhibited)
			{
				CreateBuffEffects(buff);
			}
			else
			{
				RemoveBuffEffects(handle, isPrematureRemoval: true);
			}
		}
	}

	private bool CheckBuffEffectExistence(ActiveBuffInternal buff)
	{
		BuffDefinition buffDefinition = buff?.Config;
		if (buffDefinition == null)
		{
			CombatLog instance = CombatLog.Instance;
			BaseBuffComponent buffComponent = BuffComponent;
			Entity entity = ((buffComponent != null) ? ((EntityComponent)buffComponent).Entity : null);
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("buffId", buff?.Id);
			buffer[1] = ("handleId", buff?.Handle);
			buffer[2] = ("持有者", buff?.GetOwnerDebugName());
			instance.Error(CombatLog.EDebugModule.Buff, entity, "处理buff额外效果逻辑时找不到对应的buffRef", buffer);
			return false;
		}
		if (!buffDefinition.HasBuffEffect)
		{
			return false;
		}
		return true;
	}

	private void CreateBuffEffects(ActiveBuffInternal buff)
	{
		int handle = buff.Handle;
		long id = buff.Id;
		if (ActivatedHandles.Contains(handle))
		{
			CombatLog instance = CombatLog.Instance;
			BaseBuffComponent buffComponent = BuffComponent;
			Entity entity = ((buffComponent != null) ? ((EntityComponent)buffComponent).Entity : null);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", id);
			buffer[1] = ("handle", handle);
			instance.Error(CombatLog.EDebugModule.Buff, entity, "重复创建Buff额外效果", buffer);
			return;
		}
		CharacterBuffComponent instigatorBuffComponent = buff.GetInstigatorBuffComponent();
		ActivatedHandles.Add(handle);
		List<(ExtraEffectParameters, RequireAndLimits)> list = new List<(ExtraEffectParameters, RequireAndLimits)>();
		if (buff.Config.EffectInfos != null)
		{
			ExtraEffectParameters[] effectInfos = buff.Config.EffectInfos;
			foreach (ExtraEffectParameters extraEffectParameters in effectInfos)
			{
				list.Add((extraEffectParameters, ExtraEffectLibrary.BuffExtraEffectLibrary.ResolveRequireAndLimits(id, extraEffectParameters, buff.Level)));
			}
		}
		BaseBuffComponent buffComponent2 = BuffComponent;
		if (list == null || buffComponent2 == null || !((EntityComponent)buffComponent2).Valid)
		{
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			ExtraEffectParameters item = list[j].Item1;
			RequireAndLimits item2 = list[j].Item2;
			EExtraEffectId extraEffectId = item.ExtraEffectId;
			Type buffEffectClass = ExtraEffectDefine.GetBuffEffectClass(extraEffectId);
			if (buffEffectClass != null)
			{
				BuffEffect buffEffect = BuffEffect.Create(buffEffectClass, handle, j, item2, BuffComponent, instigatorBuffComponent, item);
				Add(buffEffect);
				try
				{
					buffEffect.OnCreated();
				}
				catch (Exception e)
				{
					CombatLog instance2 = CombatLog.Instance;
					BaseBuffComponent buffComponent3 = BuffComponent;
					Entity entity2 = ((buffComponent3 != null) ? ((EntityComponent)buffComponent3).Entity : null);
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("buffId", id);
					buffer2[1] = ("handle", handle);
					buffer2[2] = ("effectId", extraEffectId);
					buffer2[3] = ("effectClass", buffEffectClass.Name);
					instance2.ErrorWithStack(CombatLog.EDebugModule.Buff, entity2, "Buff额外效果 OnCreated 异常，已隔离该效果", e, buffer2);
				}
			}
		}
	}

	private void RemoveBuffEffects(int handleId, bool isPrematureRemoval)
	{
		if (!ActivatedHandles.Contains(handleId))
		{
			CombatLog instance = CombatLog.Instance;
			BaseBuffComponent buffComponent = BuffComponent;
			Entity entity = ((buffComponent != null) ? ((EntityComponent)buffComponent).Entity : null);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("handleId", handleId);
			ref(string, object) reference = ref buffer[1];
			BaseBuffComponent buffComponent2 = BuffComponent;
			reference = ("entity", (buffComponent2 == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)buffComponent2).Entity?)).Id);
			instance.Warn(CombatLog.EDebugModule.Buff, entity, "尝试移除不存在的buff额外效果实例", buffer);
		}
		ActivatedHandles.Remove(handleId);
		IEnumerable<BuffEffect> effectsByHandle = GetEffectsByHandle(handleId);
		foreach (BuffEffect item in effectsByHandle)
		{
			item.OnRemoved(isPrematureRemoval);
		}
		foreach (BuffEffect item2 in effectsByHandle)
		{
			RemoveFromTypeIndex(item2);
		}
		EffectHolder.Remove(handleId);
	}

	private void Add(BuffEffect effect)
	{
		int activeHandleId = effect.ActiveHandleId;
		if (activeHandleId < 0)
		{
			CombatLog instance = CombatLog.Instance;
			BaseBuffComponent buffComponent = BuffComponent;
			instance.Warn(CombatLog.EDebugModule.Buff, (buffComponent != null) ? ((EntityComponent)buffComponent).Entity : null, "invalid handleId when trying to add effect in holder.", ("handle", (object)activeHandleId));
			return;
		}
		if (!EffectHolder.ContainsKey(activeHandleId))
		{
			EffectHolder[activeHandleId] = new List<BuffEffect>();
		}
		List<BuffEffect> list = EffectHolder[activeHandleId];
		foreach (BuffEffect item in list)
		{
			if (item == effect)
			{
				CombatLog instance2 = CombatLog.Instance;
				BaseBuffComponent buffComponent2 = BuffComponent;
				instance2.Warn(CombatLog.EDebugModule.Buff, (buffComponent2 != null) ? ((EntityComponent)buffComponent2).Entity : null, "duplicated handle when trying to add ExtraEffect.", ("handle", (object)activeHandleId));
				return;
			}
		}
		list.Add(effect);
		AddToTypeIndex(effect);
	}

	private void AddToTypeIndex(BuffEffect effect)
	{
		Type type = effect.GetType();
		if (!EffectsByType.TryGetValue(type, out List<BuffEffect> value))
		{
			value = new List<BuffEffect>();
			EffectsByType[type] = value;
		}
		value.Add(effect);
	}

	private void RemoveFromTypeIndex(BuffEffect effect)
	{
		if (EffectsByType.TryGetValue(effect.GetType(), out List<BuffEffect> value))
		{
			value.Remove(effect);
		}
	}

	public void Clear()
	{
		EffectHolder.Clear();
		EffectsByType.Clear();
		ActivatedHandles.Clear();
	}

	public IEnumerable<T> FilterById<T>(EExtraEffectId effectId, Func<T, bool>? filterFunction = null) where T : BuffEffect
	{
		Type buffClass = ExtraEffectDefine.GetBuffEffectClass(effectId);
		if (buffClass == null)
		{
			yield break;
		}
		foreach (KeyValuePair<Type, List<BuffEffect>> item in EffectsByType)
		{
			if (item.Value.Count == 0 || !buffClass.IsAssignableFrom(item.Key))
			{
				continue;
			}
			foreach (T item2 in item.Value)
			{
				if (filterFunction == null || filterFunction(item2))
				{
					yield return item2;
				}
			}
		}
	}

	public IEnumerable<T> FilterById<T>(EExtraEffectId[] effectIds, Func<T, bool>? filterFunction = null) where T : BuffEffect
	{
		foreach (KeyValuePair<Type, List<BuffEffect>> item in EffectsByType)
		{
			if (item.Value.Count == 0 || !MatchAnyId(item.Key, effectIds))
			{
				continue;
			}
			foreach (T item2 in item.Value)
			{
				if (filterFunction == null || filterFunction(item2))
				{
					yield return item2;
				}
			}
		}
	}

	public bool HasAnyById(EExtraEffectId[] effectIds)
	{
		if (EffectsByType.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<Type, List<BuffEffect>> item in EffectsByType)
		{
			if (item.Value.Count > 0 && MatchAnyId(item.Key, effectIds))
			{
				return true;
			}
		}
		return false;
	}

	public void CollectById<T>(EExtraEffectId[] effectIds, List<T> results) where T : BuffEffect
	{
		foreach (KeyValuePair<Type, List<BuffEffect>> item in EffectsByType)
		{
			if (item.Value.Count == 0 || !MatchAnyId(item.Key, effectIds))
			{
				continue;
			}
			foreach (BuffEffect item2 in item.Value)
			{
				results.Add((T)item2);
			}
		}
	}

	private static bool MatchAnyId(Type effectType, EExtraEffectId[] effectIds)
	{
		foreach (EExtraEffectId eExtraEffectId in effectIds)
		{
			if (!MatchIdCache.TryGetValue((effectType, eExtraEffectId), out var value))
			{
				Type buffEffectClass = ExtraEffectDefine.GetBuffEffectClass(eExtraEffectId);
				value = buffEffectClass != null && buffEffectClass.IsAssignableFrom(effectType);
				MatchIdCache[(effectType, eExtraEffectId)] = value;
			}
			if (value)
			{
				return true;
			}
		}
		return false;
	}

	public T? FilterFirstById<T>(EExtraEffectId effectId, Func<T, bool>? filterFunction = null) where T : BuffEffect
	{
		Type buffEffectClass = ExtraEffectDefine.GetBuffEffectClass(effectId);
		if (buffEffectClass == null)
		{
			return null;
		}
		foreach (KeyValuePair<Type, List<BuffEffect>> item in EffectsByType)
		{
			if (item.Value.Count == 0 || !buffEffectClass.IsAssignableFrom(item.Key))
			{
				continue;
			}
			foreach (T item2 in item.Value)
			{
				if (filterFunction == null || filterFunction(item2))
				{
					return item2;
				}
			}
		}
		return null;
	}

	public T? FilterFirstById<T>(EExtraEffectId[] effectIds, Func<T, bool>? filterFunction = null) where T : BuffEffect
	{
		foreach (KeyValuePair<Type, List<BuffEffect>> item in EffectsByType)
		{
			if (item.Value.Count == 0 || !MatchAnyId(item.Key, effectIds))
			{
				continue;
			}
			foreach (T item2 in item.Value)
			{
				if (filterFunction == null || filterFunction(item2))
				{
					return item2;
				}
			}
		}
		return null;
	}

	public IEnumerable<BuffEffect> GetAllEffects()
	{
		foreach (List<BuffEffect> value in EffectHolder.Values)
		{
			if (value == null)
			{
				continue;
			}
			foreach (BuffEffect item in value)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<BuffEffect> GetEffectsByHandle(int handleId)
	{
		if (EffectHolder.TryGetValue(handleId, out List<BuffEffect> value))
		{
			return value;
		}
		return Array.Empty<BuffEffect>();
	}
}
