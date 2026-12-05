using System;
using System.Collections.Generic;
using Aki.Protocol;

public class SquadPropComponent : EntityComponent, ISquadAttributeSet, IStaticVariableResetter
{
	public int PlayerId;

	private readonly float[] BaseValues = new float[3];

	private readonly float[] CurrentValues = new float[3];

	private readonly Dictionary<int, ISquadModifier>[] ModifierLists = new Dictionary<int, ISquadModifier>[3];

	private static int ModifierHandleGenerator;

	protected readonly Dictionary<ESquadAttributeType, HashSet<SquadAttrChangeListener>> CurrentValueListenerMap = new Dictionary<ESquadAttributeType, HashSet<SquadAttrChangeListener>>();

	protected readonly HashSet<SquadAttrChangeListener> AnyCurrentValueListenerSet = new HashSet<SquadAttrChangeListener>();

	[StaticVariableRuleIgnore]
	private static readonly Stat DispatchCurrentValueEventStat;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ESquadAttributeType, Stat> StatCurrentAttrEventMap;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatAnyCurrentAttrEvent;

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	static SquadPropComponent()
	{
		DispatchCurrentValueEventStat = Stat.Create("SquadPropComponent.DispatchCurrentValueEvent", "STATGROUP_KuroBattle", "");
		StatCurrentAttrEventMap = new Dictionary<ESquadAttributeType, Stat>();
		StatAnyCurrentAttrEvent = Stat.Create("Squad AnyCurrentAttr event", "STATGROUP_KuroBattle", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ModifierHandleGenerator = 100;
	}

	public static void ResetStaticDefaultValue()
	{
		ModifierHandleGenerator = 100;
	}

	public bool IsWritableAttribute(ESquadAttributeType attrId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return SquadAttributeTypes.squadWritableAttributeIds.Contains(attrId);
	}

	public bool IsLocalAttribute(ESquadAttributeType attrId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return SquadAttributeTypes.squadLocalAttributeIds.Contains(attrId);
	}

	public static SquadPropComponent? GetByEntity(Entity? entity)
	{
		int valueOrDefault = ((entity == null) ? ((int?)null) : entity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId()).GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			return null;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(valueOrDefault);
		if (playerEntity == null)
		{
			return null;
		}
		return ((Entity)playerEntity).GetComponent<SquadPropComponent>();
	}

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		for (int i = 0; i < 3; i++)
		{
			BaseValues[i] = 0f;
			CurrentValues[i] = 0f;
			ModifierLists[i] = new Dictionary<int, ISquadModifier>();
		}
		return true;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		PlayerId = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		InitFromPbData();
		return true;
	}

	protected override void OnActivate()
	{
		InitFromPbData();
	}

	protected override bool OnEnd()
	{
		CurrentValueListenerMap.Clear();
		AnyCurrentValueListenerSet.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		Array.Clear(BaseValues, 0, BaseValues.Length);
		Array.Clear(CurrentValues, 0, CurrentValues.Length);
		Array.Clear(ModifierLists, 0, ModifierLists.Length);
		return true;
	}

	private void InitFromPbData()
	{
		CreatureDataComponent creatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		SquadPropComponentPb val;
		if (creatureDataComponent == null || !creatureDataComponent.ComponentDataMap.TryGetValue("SquadPropComponentPb", out EntityComponentPb value))
		{
			val = null;
		}
		else
		{
			val = ((value != null) ? value.SquadPropComponentPb : null);
		}
		if (((val != null) ? val.Attributes : null) != null)
		{
			ApplyAttributes((IReadOnlyList<GameplayAttributeData>)val.Attributes);
		}
	}

	public void ApplyAttributes(IReadOnlyList<GameplayAttributeData> attributes)
	{
		foreach (GameplayAttributeData attribute in attributes)
		{
			int attributeType = attribute.AttributeType;
			if (attributeType != 0)
			{
				SyncValueFromServer((ESquadAttributeType)attributeType, attribute.BaseValue, attribute.CurrentValue);
			}
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void SquadPropChangedNotify(Entity? entity, SquadPropChangedNotify data, CombatCommon? combatCommon = null)
	{
		SquadPropComponent squadPropComponent = ((entity != null) ? entity.GetComponent<SquadPropComponent>() : null);
		if (squadPropComponent != null && data.Attributes != null)
		{
			squadPropComponent.ApplyAttributes((IReadOnlyList<GameplayAttributeData>)data.Attributes);
		}
	}

	public void SyncValueFromServer(ESquadAttributeType attrId, float baseValue, float currentValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected I4, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attrId > 0 && (int)attrId < 3 && !IsLocalAttribute(attrId))
		{
			int num = (int)attrId;
			if (BaseValues[num] != baseValue)
			{
				BaseValues[num] = baseValue;
			}
			float oldValue = CurrentValues[num];
			CurrentValues[num] = currentValue;
			DispatchCurrentValueEvent(attrId, currentValue, oldValue);
			if (SquadAttributeTypes.squadAttrIdsMaxToAttrId.TryGetValue(attrId, out var value))
			{
				UpdateCurAndDispatch(value);
			}
		}
	}

	public void SetBaseValue(ESquadAttributeType attrId, float value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attrId <= 0 || (int)attrId >= 3 || !IsWritableAttribute(attrId))
		{
			return;
		}
		float num = value;
		if (!SquadAttributeTypes.squadAttrsNotClampZero.Contains(attrId))
		{
			num = Math.Max(num, 0f);
		}
		if (SquadAttributeTypes.squadStateAttributeIds.Contains(attrId))
		{
			float? maxValue = GetMaxValue(attrId);
			if (maxValue.HasValue)
			{
				num = Math.Min(num, maxValue.Value);
			}
		}
		num = (float)Math.Floor(num);
		BaseValues[attrId] = num;
		UpdateCurAndDispatch(attrId);
	}

	public void AddBaseValue(ESquadAttributeType attrId, float value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SetBaseValue(attrId, BaseValues[attrId] + value);
	}

	public float GetBaseValue(ESquadAttributeType attrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return BaseValues[attrId];
	}

	public float GetCurrentValue(ESquadAttributeType attrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CurrentValues[attrId];
	}

	private float? GetMaxValue(ESquadAttributeType attrId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (SquadAttributeTypes.squadAttrIdsWithMax.TryGetValue(attrId, out var value))
		{
			return GetCurrentValue(value);
		}
		return null;
	}

	public SquadAttributeSnapshot TakeSnapshot()
	{
		SquadAttributeSnapshot squadAttributeSnapshot = new SquadAttributeSnapshot();
		Array.Copy(BaseValues, squadAttributeSnapshot.BaseValues, 3);
		Array.Copy(CurrentValues, squadAttributeSnapshot.CurrentValues, 3);
		return squadAttributeSnapshot;
	}

	private void UpdateCurAndDispatch(ESquadAttributeType attrId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)attrId;
		float num2 = CurrentValues[num];
		UpdateCurrentValue(attrId);
		float num3 = CurrentValues[num];
		DispatchCurrentValueEvent(attrId, num3, num2);
		if (num3 != num2 && SquadAttributeTypes.squadAttrIdsMaxToAttrId.TryGetValue(attrId, out var value))
		{
			UpdateCurAndDispatch(value);
		}
	}

	private void UpdateCurrentValue(ESquadAttributeType attrId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (IsWritableAttribute(attrId))
		{
			int num = (int)attrId;
			float val = (SquadAttributeTypes.squadStateAttributeIds.Contains(attrId) ? BaseValues[num] : EvaluateModifiers(attrId));
			val = Math.Max(val, 0f);
			float? maxValue = GetMaxValue(attrId);
			if (maxValue.HasValue)
			{
				val = Math.Min(val, maxValue.Value);
			}
			if (CurrentValues[num] != val)
			{
				CurrentValues[num] = val;
			}
		}
	}

	public int AddModifier(ESquadAttributeType attrId, ISquadModifier modifier)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected I4, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attrId <= 0 || (int)attrId >= 3)
		{
			return -1;
		}
		if (!IsWritableAttribute(attrId))
		{
			return -1;
		}
		if (SquadAttributeTypes.squadStateAttributeIds.Contains(attrId))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "[SquadProp] 禁止给状态属性添加Modifier（状态属性Cur直接取Base，Modifier不生效）", new ReadOnlySpan<(string, object)>(("attrId", (object)attrId)));
			return -1;
		}
		int num = (int)attrId;
		int num2 = ModifierHandleGenerator++;
		ModifierLists[num] = ModifierLists[num] ?? new Dictionary<int, ISquadModifier>();
		ModifierLists[num][num2] = modifier;
		UpdateCurAndDispatch(attrId);
		return num2;
	}

	public void RemoveModifier(ESquadAttributeType attrId, int handle)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, ISquadModifier> obj = ModifierLists[attrId];
		if (obj != null && obj.Remove(handle))
		{
			UpdateCurAndDispatch(attrId);
		}
	}

	public IEnumerable<ISquadModifier> GetAllModifiers(ESquadAttributeType attrId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, ISquadModifier> dictionary = ModifierLists[attrId];
		if (dictionary == null)
		{
			yield break;
		}
		foreach (ISquadModifier value in dictionary.Values)
		{
			yield return value;
		}
	}

	private float EvaluateModifiers(ESquadAttributeType attrId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		int num = (int)attrId;
		float num2 = BaseValues[num];
		Dictionary<int, ISquadModifier> dictionary = ModifierLists[num];
		if (dictionary == null || dictionary.Count == 0)
		{
			return num2;
		}
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		bool flag = false;
		int num6 = int.MaxValue;
		float result = 0f;
		foreach (KeyValuePair<int, ISquadModifier> item in dictionary)
		{
			ISquadModifier value = item.Value;
			if (!(value is SquadAddValueModifier squadAddValueModifier))
			{
				if (!(value is SquadAddRateModifier squadAddRateModifier))
				{
					if (!(value is SquadAdvancedMulModifier squadAdvancedMulModifier))
					{
						if (value is SquadOverrideModifier squadOverrideModifier && item.Key < num6)
						{
							flag = true;
							num6 = item.Key;
							result = squadOverrideModifier.Value;
						}
					}
					else
					{
						num4 += squadAdvancedMulModifier.Value;
					}
				}
				else
				{
					num3 += squadAddRateModifier.Value;
				}
			}
			else
			{
				num5 += squadAddValueModifier.Value;
			}
		}
		if (flag)
		{
			return result;
		}
		return (float)Math.Floor((num2 * (num3 * 0.0001f + 1f) + num5) * (num4 * 0.0001f + 1f));
	}

	public void AddListener(ESquadAttributeType attrId, SquadAttrChangeListener callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentValueListenerMap.TryGetValue(attrId, out HashSet<SquadAttrChangeListener> value))
		{
			value = new HashSet<SquadAttrChangeListener>();
			CurrentValueListenerMap[attrId] = value;
		}
		value.Add(callback);
	}

	public void AddListeners(ESquadAttributeType[] attrIds, SquadAttrChangeListener callback)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		foreach (ESquadAttributeType attrId in attrIds)
		{
			AddListener(attrId, callback);
		}
	}

	public bool RemoveListener(ESquadAttributeType attrId, SquadAttrChangeListener callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentValueListenerMap.TryGetValue(attrId, out HashSet<SquadAttrChangeListener> value))
		{
			return value.Remove(callback);
		}
		return false;
	}

	public void RemoveListeners(ESquadAttributeType[] attrIds, SquadAttrChangeListener callback)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		foreach (ESquadAttributeType attrId in attrIds)
		{
			RemoveListener(attrId, callback);
		}
	}

	public void AddGeneralListener(SquadAttrChangeListener listener)
	{
		AnyCurrentValueListenerSet.Add(listener);
	}

	public void RemoveGeneralListener(SquadAttrChangeListener listener)
	{
		AnyCurrentValueListenerSet.Remove(listener);
	}

	public void DispatchCurrentValueEvent(ESquadAttributeType attrId, float newValue, float oldValue)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (oldValue != newValue)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)103, $"[SquadProp] 属性变化 PlayerId={PlayerId} attrId={attrId} {oldValue} -> {newValue}", default(ReadOnlySpan<(string, object)>));
			DispatchCurrentValueEventImplement(attrId, newValue, oldValue);
		}
	}

	protected void DispatchCurrentValueEventImplement(ESquadAttributeType attrId, float newValue, float oldValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		SquadAttrChangeListener[] array2;
		if (CurrentValueListenerMap.TryGetValue(attrId, out HashSet<SquadAttrChangeListener> value))
		{
			if (!StatCurrentAttrEventMap.TryGetValue(attrId, out Stat value2))
			{
				value2 = Stat.CreateNoFlameGraph($"Squad CurrentAttr#{attrId} event", "STATGROUP_KuroBattle", "");
				StatCurrentAttrEventMap[attrId] = value2;
			}
			SquadAttrChangeListener[] array = new SquadAttrChangeListener[value.Count];
			value.CopyTo(array);
			array2 = array;
			foreach (SquadAttrChangeListener squadAttrChangeListener in array2)
			{
				if (value.Contains(squadAttrChangeListener))
				{
					try
					{
						squadAttrChangeListener(attrId, newValue, oldValue);
					}
					catch (Exception e)
					{
						CombatLog.Instance.ErrorWithStack(CombatLog.EDebugModule.Attribute, ((EntityComponent)this).Entity, "小队属性回调异常", e, ("属性", (object)attrId));
					}
				}
			}
		}
		SquadAttrChangeListener[] array3 = new SquadAttrChangeListener[AnyCurrentValueListenerSet.Count];
		AnyCurrentValueListenerSet.CopyTo(array3);
		array2 = array3;
		foreach (SquadAttrChangeListener squadAttrChangeListener2 in array2)
		{
			if (AnyCurrentValueListenerSet.Contains(squadAttrChangeListener2))
			{
				try
				{
					squadAttrChangeListener2(attrId, newValue, oldValue);
				}
				catch (Exception e2)
				{
					CombatLog.Instance.ErrorWithStack(CombatLog.EDebugModule.Attribute, ((EntityComponent)this).Entity, "小队属性全局回调异常", e2, ("属性", (object)attrId));
				}
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SquadPropComponent squadPropComponent = (SquadPropComponent)(object)componentTemplate;
		PlayerId = squadPropComponent.PlayerId;
		if (squadPropComponent.CurrentValueListenerMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentValueListenerMap), "CurrentValueListenerMap"))
		{
			return false;
		}
		if (squadPropComponent.AnyCurrentValueListenerSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<SquadAttrChangeListener>(AnyCurrentValueListenerSet), "AnyCurrentValueListenerSet"))
		{
			return false;
		}
		return true;
	}
}
