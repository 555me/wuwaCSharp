using System.Collections.Generic;
using Aki.Protocol;

public class CombatValComponent : EntityComponent
{
	private readonly Dictionary<CombatValType, float> ValueMap = new Dictionary<CombatValType, float>();

	private readonly Dictionary<CombatValType, ICombatValDecayState> DecayStateMap = new Dictionary<CombatValType, ICombatValDecayState>();

	private readonly Dictionary<CombatValType, HashSet<TCombatValChangeListener>> ValueListenerMap = new Dictionary<CombatValType, HashSet<TCombatValChangeListener>>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public float GetValue(CombatValType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!ValueMap.TryGetValue(type, out var value))
		{
			return 0f;
		}
		return value;
	}

	protected override bool OnStart()
	{
		ValueMap.Clear();
		DecayStateMap.Clear();
		return true;
	}

	protected override bool OnEnd()
	{
		StopAllDecay();
		ValueMap.Clear();
		ClearAllListeners();
		return true;
	}

	public void SetValue(CombatValType type, float value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		StopDecay(type);
		UpdateValue(type, value);
	}

	public void BeginDecay(CombatValType type, float currentValue, float targetValue, float decayRemain)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (decayRemain <= 0f)
		{
			SetValue(type, targetValue);
			return;
		}
		ICombatValDecayState value = new ICombatValDecayState
		{
			Type = type,
			StartValue = currentValue,
			TargetValue = targetValue,
			RemainTime = decayRemain,
			TotalTime = decayRemain
		};
		DecayStateMap[type] = value;
	}

	public void StopDecay(CombatValType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DecayStateMap.Remove(type);
	}

	public void StopAllDecay()
	{
		DecayStateMap.Clear();
	}

	public bool IsDecaying(CombatValType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return DecayStateMap.ContainsKey(type);
	}

	public void AddCombatValListener(CombatValType type, TCombatValChangeListener callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!ValueListenerMap.TryGetValue(type, out HashSet<TCombatValChangeListener> value))
		{
			value = new HashSet<TCombatValChangeListener>();
			ValueListenerMap[type] = value;
		}
		value.Add(callback);
	}

	public bool RemoveCombatValListener(CombatValType type, TCombatValChangeListener callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!ValueListenerMap.TryGetValue(type, out HashSet<TCombatValChangeListener> value))
		{
			return false;
		}
		return value.Remove(callback);
	}

	private void ClearAllListeners()
	{
		foreach (HashSet<TCombatValChangeListener> value in ValueListenerMap.Values)
		{
			value.Clear();
		}
		ValueListenerMap.Clear();
	}

	protected override void OnTick(float delta)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (DecayStateMap.Count == 0)
		{
			return;
		}
		List<CombatValType> list = new List<CombatValType>();
		foreach (ICombatValDecayState value2 in DecayStateMap.Values)
		{
			value2.RemainTime -= delta;
			if (value2.RemainTime <= 0f)
			{
				UpdateValue(value2.Type, value2.TargetValue);
				list.Add(value2.Type);
				continue;
			}
			float num = MathUtils.Instance.Clamp((value2.TotalTime - value2.RemainTime) / value2.TotalTime, 0f, 1f);
			float value = value2.StartValue + (value2.TargetValue - value2.StartValue) * num;
			ValueMap[value2.Type] = value;
			DispatchValueChange(value2.Type, value, isDecaying: true);
		}
		foreach (CombatValType item in list)
		{
			DecayStateMap.Remove(item);
		}
	}

	private void UpdateValue(CombatValType type, float value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ValueMap[type] = value;
		DispatchValueChange(type, value, isDecaying: false);
	}

	private void DispatchValueChange(CombatValType type, float value, bool isDecaying)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!ValueListenerMap.TryGetValue(type, out HashSet<TCombatValChangeListener> value2))
		{
			return;
		}
		foreach (TCombatValChangeListener item in value2)
		{
			item(value, isDecaying);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void OnCombatValNotify(Entity? entity, CombatValNotify data, CombatCommon? combatCommon = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		((entity != null) ? entity.GetComponent<CombatValComponent>() : null)?.SetValue(data.Type, data.Value);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void OnCombatValDecayBeginNotify(Entity? entity, CombatValDecayBeginNotify data, CombatCommon? combatCommon = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		((entity != null) ? entity.GetComponent<CombatValComponent>() : null)?.BeginDecay(data.Type, data.Value, 0f, data.DecayRemain);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CombatValComponent combatValComponent = (CombatValComponent)(object)componentTemplate;
		if (combatValComponent.ValueMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ValueMap), "ValueMap"))
		{
			return false;
		}
		if (combatValComponent.DecayStateMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DecayStateMap), "DecayStateMap"))
		{
			return false;
		}
		if (combatValComponent.ValueListenerMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ValueListenerMap), "ValueListenerMap"))
		{
			return false;
		}
		return true;
	}
}
