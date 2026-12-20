using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelEntityAbility;

public class LevelEntityAbilityContainer
{
	private readonly Dictionary<ELevelEntityAbilityType, LevelEntityAbilityBase> Abilities = new Dictionary<ELevelEntityAbilityType, LevelEntityAbilityBase>();

	private readonly List<List<LevelEntityAbilityBase>> PhaseBuckets = new List<List<LevelEntityAbilityBase>>();

	private bool SortedDirty;

	private readonly Dictionary<int, HashSet<ELevelEntityAbilityBlockKey>> BlockedTagMap = new Dictionary<int, HashSet<ELevelEntityAbilityBlockKey>>();

	private readonly Dictionary<ELevelEntityAbilityType, HashSet<ELevelEntityAbilityBlockKey>> BlockedAbilityMap = new Dictionary<ELevelEntityAbilityType, HashSet<ELevelEntityAbilityBlockKey>>();

	private readonly HashSet<ELevelEntityAbilityType> ActivatedAbilities = new HashSet<ELevelEntityAbilityType>();

	private readonly HashSet<ELevelEntityAbilityType> BlockedAbilities = new HashSet<ELevelEntityAbilityType>();

	private readonly Dictionary<ELevelEntityAbilityType, Delegate> AbilityEventHandlers = new Dictionary<ELevelEntityAbilityType, Delegate>();

	private readonly Entity Entity;

	public LevelEntityAbilityContainer(Entity Entity)
	{
		this.Entity = Entity;
		for (int i = 0; i < 2; i++)
		{
			PhaseBuckets.Add(new List<LevelEntityAbilityBase>());
		}
	}

	public void Destroy()
	{
		foreach (ELevelEntityAbilityType activatedAbility in ActivatedAbilities)
		{
			try
			{
				Abilities.GetValueOrDefault(activatedAbility)?.OnDeactivated(Entity);
			}
			catch (Exception err)
			{
				LogAbilityError("LevelEntityAbility Deactivated执行异常", activatedAbility, err);
			}
		}
		foreach (KeyValuePair<ELevelEntityAbilityType, LevelEntityAbilityBase> ability in Abilities)
		{
			UnregisterEvents(ability.Key);
			ability.Value.OnDestroy(Entity);
		}
		ActivatedAbilities.Clear();
		Abilities.Clear();
		AbilityEventHandlers.Clear();
		BlockedAbilities.Clear();
		BlockedTagMap.Clear();
		BlockedAbilityMap.Clear();
		SortedDirty = false;
		foreach (List<LevelEntityAbilityBase> phaseBucket in PhaseBuckets)
		{
			phaseBucket.Clear();
		}
	}

	public bool AddAbilities(List<ELevelEntityAbilityType> types)
	{
		foreach (ELevelEntityAbilityType type in types)
		{
			if (!AddAbility(type))
			{
				return false;
			}
		}
		return true;
	}

	public bool TryAddAbilitiesTransactional(IReadOnlyList<ELevelEntityAbilityType> types, List<ELevelEntityAbilityType>? addedTypes = null)
	{
		List<ELevelEntityAbilityType> list = addedTypes ?? new List<ELevelEntityAbilityType>();
		int count = list.Count;
		foreach (ELevelEntityAbilityType type in types)
		{
			if (Abilities.ContainsKey(type))
			{
				continue;
			}
			if (AddAbility(type))
			{
				list.Add(type);
				continue;
			}
			for (int num = list.Count - 1; num >= count; num--)
			{
				RemoveAbility(list[num]);
				list.RemoveAt(num);
			}
			return false;
		}
		return true;
	}

	public LevelEntityAbilityBase? GetAbility(ELevelEntityAbilityType type)
	{
		return Abilities.GetValueOrDefault(type);
	}

	public T? GetAbility<T>(ELevelEntityAbilityType type) where T : LevelEntityAbilityBase
	{
		return GetAbility(type) as T;
	}

	public bool IsAbilityActivated(ELevelEntityAbilityType type)
	{
		return ActivatedAbilities.Contains(type);
	}

	public bool AddAbility(ELevelEntityAbilityType type)
	{
		if (Abilities.ContainsKey(type))
		{
			return true;
		}
		LevelEntityAbilityBase levelEntityAbilityBase = LevelEntityAbilityCenter.Instance.CreateAbility(type);
		if (levelEntityAbilityBase == null || !levelEntityAbilityBase.OnAddAbility(Entity))
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)49, "LevelEntityAbility AddAbility失败", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return false;
		}
		Abilities[type] = levelEntityAbilityBase;
		SortedDirty = true;
		RegisterEvents(type);
		if (IsAbilityBlocked(type))
		{
			BlockedAbilities.Add(type);
			return true;
		}
		SafeEvaluateAbility(levelEntityAbilityBase);
		return true;
	}

	public void RemoveAbilities(List<ELevelEntityAbilityType> types)
	{
		foreach (ELevelEntityAbilityType type in types)
		{
			RemoveAbility(type);
		}
	}

	public void RemoveAbility(ELevelEntityAbilityType type)
	{
		if (!Abilities.ContainsKey(type))
		{
			return;
		}
		if (ActivatedAbilities.Contains(type))
		{
			ActivatedAbilities.Remove(type);
			try
			{
				Abilities.GetValueOrDefault(type)?.OnDeactivated(Entity);
			}
			catch (Exception err)
			{
				LogAbilityError("LevelEntityAbility Deactivated执行异常", type, err);
			}
		}
		UnregisterEvents(type);
		Abilities.Remove(type);
		BlockedAbilities.Remove(type);
		SortedDirty = true;
	}

	public void BlockAbility(ELevelEntityAbilityType type, ELevelEntityAbilityBlockKey key)
	{
		if (!BlockedAbilityMap.TryGetValue(type, out HashSet<ELevelEntityAbilityBlockKey> value))
		{
			value = new HashSet<ELevelEntityAbilityBlockKey>();
			BlockedAbilityMap[type] = value;
		}
		if (value.Add(key) && value.Count == 1)
		{
			RefreshBlockAbility(type);
		}
	}

	public void UnblockAbility(ELevelEntityAbilityType type, ELevelEntityAbilityBlockKey key)
	{
		if (BlockedAbilityMap.TryGetValue(type, out HashSet<ELevelEntityAbilityBlockKey> value) && value.Remove(key) && value.Count == 0)
		{
			BlockedAbilityMap.Remove(type);
			RefreshBlockAbility(type);
		}
	}

	public void BlockAbilities(int tag, ELevelEntityAbilityBlockKey key)
	{
		HashSet<ELevelEntityAbilityBlockKey> hashSet = BlockedTagMap.GetValueOrDefault(tag);
		if (hashSet == null)
		{
			hashSet = new HashSet<ELevelEntityAbilityBlockKey>();
			BlockedTagMap[tag] = hashSet;
		}
		int count = hashSet.Count;
		if (hashSet.Add(key) && count <= 0)
		{
			RefreshBlockAbilities(tag);
		}
	}

	public void UnblockAbilities(int tag, ELevelEntityAbilityBlockKey key)
	{
		HashSet<ELevelEntityAbilityBlockKey> valueOrDefault = BlockedTagMap.GetValueOrDefault(tag);
		if (valueOrDefault != null && valueOrDefault.Contains(key))
		{
			valueOrDefault.Remove(key);
			if (valueOrDefault.Count == 0)
			{
				BlockedTagMap.Remove(tag);
				RefreshBlockAbilities(tag);
			}
		}
	}

	private void RefreshBlockAbilities(int tag)
	{
		IReadOnlySet<ELevelEntityAbilityType> abilitiesByBlockTag = LevelEntityAbilityCenter.Instance.GetAbilitiesByBlockTag(tag);
		if (abilitiesByBlockTag == null)
		{
			return;
		}
		foreach (ELevelEntityAbilityType item in abilitiesByBlockTag)
		{
			RefreshBlockAbility(item);
		}
	}

	private void RefreshBlockAbility(ELevelEntityAbilityType type)
	{
		LevelEntityAbilityBase valueOrDefault = Abilities.GetValueOrDefault(type);
		if (valueOrDefault == null)
		{
			return;
		}
		if (!IsAbilityBlocked(type))
		{
			if (BlockedAbilities.Remove(type))
			{
				SafeEvaluateAbility(valueOrDefault);
			}
		}
		else if (BlockedAbilities.Add(type))
		{
			try
			{
				UpdateAbilityActivate(valueOrDefault, activate: false);
			}
			catch (Exception err)
			{
				LogAbilityError("LevelEntityAbility Deactivated执行异常", type, err);
			}
		}
	}

	private bool IsAbilityBlocked(ELevelEntityAbilityType type)
	{
		if (BlockedAbilityMap.ContainsKey(type))
		{
			return true;
		}
		List<int> list = LevelEntityAbilityCenter.Instance.GetConfig(type)?.BlockedTags;
		if (list != null)
		{
			return NoLinq.Any<int>((IEnumerable<int>)list, (Func<int, bool>)((int tag) => BlockedTagMap.ContainsKey(tag)));
		}
		return false;
	}

	private void UpdateAbilityActivate(LevelEntityAbilityBase abilityBase, bool activate)
	{
		ELevelEntityAbilityType type = abilityBase.Type;
		if (activate)
		{
			if (!ActivatedAbilities.Contains(type))
			{
				ActivatedAbilities.Add(type);
				abilityBase.OnActivated(Entity);
			}
		}
		else if (ActivatedAbilities.Contains(type))
		{
			ActivatedAbilities.Remove(type);
			abilityBase.OnDeactivated(Entity);
		}
	}

	private void EvaluateAbility(LevelEntityAbilityBase abilityBase)
	{
		ELevelEntityAbilityType type = abilityBase.Type;
		if (ActivatedAbilities.Contains(type))
		{
			if (abilityBase.ShouldDeactivate(Entity))
			{
				UpdateAbilityActivate(abilityBase, activate: false);
			}
		}
		else if (abilityBase.ShouldActivate(Entity))
		{
			UpdateAbilityActivate(abilityBase, activate: true);
		}
	}

	private void SafeEvaluateAbility(LevelEntityAbilityBase abilityBase)
	{
		try
		{
			EvaluateAbility(abilityBase);
		}
		catch (Exception err)
		{
			LogAbilityError("LevelEntityAbility Evaluate执行异常", abilityBase.Type, err);
		}
	}

	private void RegisterEvents(ELevelEntityAbilityType type)
	{
		List<EEventName> list = LevelEntityAbilityCenter.Instance.GetConfig(type)?.Events;
		if (list == null)
		{
			return;
		}
		Entity entity = Entity;
		if (entity == null)
		{
			return;
		}
		Delegate obj = (Action)(() =>
		{
			RequestEvaluate(type);
		});
		AbilityEventHandlers[type] = obj;
		foreach (EEventName item in list)
		{
			EventSystem.Instance.AddWithTarget(entity, item, obj);
		}
	}

	private void UnregisterEvents(ELevelEntityAbilityType type)
	{
		Delegate valueOrDefault = AbilityEventHandlers.GetValueOrDefault(type);
		if ((object)valueOrDefault == null)
		{
			return;
		}
		Entity entity = Entity;
		List<EEventName> list = LevelEntityAbilityCenter.Instance.GetConfig(type)?.Events;
		if (entity != null && list != null)
		{
			foreach (EEventName item in list)
			{
				EventSystem.Instance.RemoveWithTarget(entity, item, valueOrDefault);
			}
		}
		AbilityEventHandlers.Remove(type);
	}

	private void RequestEvaluate(ELevelEntityAbilityType type)
	{
		if (!BlockedAbilities.Contains(type))
		{
			LevelEntityAbilityBase valueOrDefault = Abilities.GetValueOrDefault(type);
			if (valueOrDefault != null)
			{
				SafeEvaluateAbility(valueOrDefault);
			}
		}
	}

	private void LogAbilityError(string message, ELevelEntityAbilityType type, object? err)
	{
		if (err is Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("type", type);
			buffer[1] = ("entity", ((ObjectBase)(Entity?)).Id);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)346, (ELogAuthor)49, message, ex, (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("type", type);
			buffer2[1] = ("entity", ((ObjectBase)(Entity?)).Id);
			buffer2[2] = ("error", err?.ToString());
			instance2.Error((ELogModule)346, (ELogAuthor)49, message, (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void Tick(float deltaMilliseconds)
	{
		RunPhase(EAbilityTickPhase.Tick, deltaMilliseconds);
	}

	public void AfterTick(float deltaMilliseconds)
	{
		RunPhase(EAbilityTickPhase.AfterTick, deltaMilliseconds);
	}

	private void RunPhase(EAbilityTickPhase phase, float deltaMilliseconds)
	{
		if (Abilities.Count == 0)
		{
			return;
		}
		List<LevelEntityAbilityBase> phaseList = GetPhaseList(phase);
		if (phaseList.Count == 0)
		{
			return;
		}
		foreach (LevelEntityAbilityBase item in phaseList)
		{
			ELevelEntityAbilityType type = item.Type;
			if (!Abilities.ContainsKey(type) || BlockedAbilities.Contains(type))
			{
				continue;
			}
			try
			{
				if (item.NeedTickActivate)
				{
					EvaluateAbility(item);
				}
				if (ActivatedAbilities.Contains(type))
				{
					item.OnTick(Entity, deltaMilliseconds);
				}
			}
			catch (Exception err)
			{
				LogAbilityError("LevelEntityAbility Run执行异常", type, err);
			}
		}
	}

	private List<LevelEntityAbilityBase> GetPhaseList(EAbilityTickPhase phase)
	{
		if (SortedDirty)
		{
			RebuildPhaseBuckets();
			SortedDirty = false;
		}
		return PhaseBuckets[(int)phase];
	}

	private void RebuildPhaseBuckets()
	{
		foreach (List<LevelEntityAbilityBase> phaseBucket in PhaseBuckets)
		{
			phaseBucket.Clear();
		}
		foreach (LevelEntityAbilityBase value in Abilities.Values)
		{
			if (value.NeedTickActivate || value.NeedTick)
			{
				PhaseBuckets[(int)value.TickPhase].Add(value);
			}
		}
		foreach (List<LevelEntityAbilityBase> phaseBucket2 in PhaseBuckets)
		{
			phaseBucket2.Sort((LevelEntityAbilityBase a, LevelEntityAbilityBase b) => a.TickOrder - b.TickOrder);
		}
	}
}
