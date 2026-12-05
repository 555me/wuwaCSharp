using System;
using System.Collections.Generic;
using Aki.Protocol;

public class BaseAttributeComponent : EntityComponent, IAttributeSet, IStaticVariableResetter
{
	protected readonly float[] BaseValues = new float[143];

	protected readonly float[] CurrentValues = new float[143];

	protected readonly Dictionary<int, CharacterAttributeTypes.IModifier>[] ModifierLists = new Dictionary<int, CharacterAttributeTypes.IModifier>[143];

	private readonly List<CharacterAttributeTypes.IModifier> ModifierScratch = new List<CharacterAttributeTypes.IModifier>();

	private readonly List<IBoundsLocker> BoundsLockerScratch = new List<IBoundsLocker>();

	protected readonly Dictionary<EAttributeType, Dictionary<int, IBoundsLocker>> BoundsLockerMap = new Dictionary<EAttributeType, Dictionary<int, IBoundsLocker>>();

	protected readonly Dictionary<EAttributeType, float> AutoRecoverFractions = new Dictionary<EAttributeType, float>();

	protected CreatureDataComponent? CreatureDataComponent;

	protected BaseBuffComponent? BuffComponent;

	public static int ModifierHandleGenerator;

	[StaticVariableRuleIgnore]
	private static readonly Stat UpdateCurrentValueStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat AddModifierStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat RemoveModifierStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat EvaluateModifiersStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat AutoRecoverAttrStat;

	protected readonly Dictionary<EAttributeType, HashSet<Action<EAttributeType, float, float>>> CurrentValueListenerMap = new Dictionary<EAttributeType, HashSet<Action<EAttributeType, float, float>>>();

	protected readonly HashSet<Action<EAttributeType, float, float>> AnyCurrentValueListenerSet = new HashSet<Action<EAttributeType, float, float>>();

	[StaticVariableRuleIgnore]
	private static readonly Stat DispatchCurrentValueEventStat;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EAttributeType, Stat> StatCurrentAttrEventMap;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatAnyCurrentAttrEvent;

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedTickInternal => true;

	static BaseAttributeComponent()
	{
		UpdateCurrentValueStat = Stat.Create("BaseAttributeComponent.UpdateCurrentValue", "STATGROUP_KuroBattle", "");
		AddModifierStat = Stat.Create("BaseAttributeComponent.AddModifier", "STATGROUP_KuroBattle", "");
		RemoveModifierStat = Stat.Create("BaseAttributeComponent.RemoveModifier", "STATGROUP_KuroBattle", "");
		EvaluateModifiersStat = Stat.Create("BaseAttributeComponent.EvaluateModifiers", "STATGROUP_KuroBattle", "");
		AutoRecoverAttrStat = Stat.Create("BaseAttributeComponent.AutoRecoverAttr", "STATGROUP_KuroBattle", "");
		DispatchCurrentValueEventStat = Stat.Create("BaseAttributeComponent.DispatchCurrentValueEvent", "STATGROUP_KuroBattle", "");
		StatCurrentAttrEventMap = new Dictionary<EAttributeType, Stat>();
		StatAnyCurrentAttrEvent = Stat.Create("AnyCurrentAttr event", "STATGROUP_KuroBattle", "");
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

	protected override bool OnInit()
	{
		((EntityComponent)this).OnInit();
		CreatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		BuffComponent = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
		return true;
	}

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		for (int i = 0; i < 143; i++)
		{
			BaseValues[i] = 0f;
		}
		for (int j = 0; j < 143; j++)
		{
			CurrentValues[j] = 0f;
		}
		for (int k = 0; k < 143; k++)
		{
			ModifierLists[k] = new Dictionary<int, CharacterAttributeTypes.IModifier>();
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		AutoRecoverAttr(delta);
	}

	public bool IsWritableAttribute(EAttributeType attrId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterAttributeTypes.attrsAutoRecoverSpeedMap.ContainsKey(attrId) || CharacterAttributeTypes.attrsAutoRecoverMaxMap.ContainsKey(attrId))
		{
			return true;
		}
		if ((int)attrId == 85 || (int)attrId == 134)
		{
			return true;
		}
		if (CharacterAttributeTypes.specialEnergyIds.Contains(attrId))
		{
			if (BuffComponent != null)
			{
				return BuffComponent.HasBuffAuthority();
			}
			return true;
		}
		return false;
	}

	public bool IsLocalAttribute(EAttributeType attrId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attrId == 134)
		{
			return true;
		}
		if (CharacterAttributeTypes.specialEnergyIds.Contains(attrId))
		{
			if (BuffComponent != null)
			{
				return BuffComponent.HasBuffAuthority();
			}
			return true;
		}
		return false;
	}

	public void SetBaseValue(EAttributeType attrId, float value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (IsWritableAttribute(attrId))
		{
			int num = (int)attrId;
			float num2 = value;
			float? maxValue = GetMaxValue(attrId);
			if (maxValue.HasValue && CharacterAttributeTypes.stateAttributeIds.Contains(attrId))
			{
				num2 = RefreshBounds(attrId, num2, maxValue.Value);
			}
			if (Array.IndexOf(CharacterAttributeTypes.attrsNotClampZero, attrId) < 0)
			{
				num2 = Math.Max(num2, 0f);
			}
			num2 = (float)Math.Floor(num2);
			BaseValues[num] = num2;
			float oldValue = CurrentValues[num];
			UpdateCurrentValue(attrId);
			float newValue = CurrentValues[num];
			DispatchCurrentValueEvent(attrId, newValue, oldValue);
		}
	}

	public void AddBaseValue(EAttributeType attrId, float value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SetBaseValue(attrId, BaseValues[attrId] + value);
	}

	public float GetBaseValue(EAttributeType attrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return BaseValues[attrId];
	}

	public float GetCurrentValue(EAttributeType attrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CurrentValues[attrId];
	}

	public virtual void SeamlessTravelingRefresh()
	{
	}

	public virtual void ClearSpecialEnergy()
	{
	}

	private float? GetMaxValue(EAttributeType attrId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterAttributeTypes.attributeIdsWithMax.TryGetValue(attrId, out var value))
		{
			return GetCurrentValue(value);
		}
		return null;
	}

	public void SyncValueFromServer(EAttributeType attrId, float baseValue, float currentValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		if (IsLocalAttribute(attrId))
		{
			return;
		}
		int num = (int)attrId;
		if (num < 0 || num >= 143)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataComponent?.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureDataComponent?.GetPbDataId());
			buffer[2] = ("AttributeType", num);
			buffer[3] = ("BaseValue", baseValue);
			buffer[4] = ("CurrentValue", currentValue);
			buffer[5] = ("Max", 143);
			instance.Warn((ELogModule)35, (ELogAuthor)36, "[属性同步]服务端下发越界属性Id，已跳过", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (BaseValues[num] != baseValue)
		{
			BaseValues[num] = baseValue;
			AutoRecoverFractions.Remove(attrId);
		}
		float oldValue = CurrentValues[num];
		CurrentValues[num] = currentValue;
		DispatchCurrentValueEvent(attrId, currentValue, oldValue);
		if (CharacterAttributeTypes.AttributeIdsMaxToAttrId.TryGetValue(attrId, out var value))
		{
			SetBaseValue(value, BaseValues[value]);
		}
	}

	public virtual void UpdateCurrentValue(EAttributeType attrId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected I4, but got Unknown
		if (IsWritableAttribute(attrId))
		{
			float num = (CharacterAttributeTypes.stateAttributeIds.Contains(attrId) ? BaseValues[attrId] : RefreshNonStateBounds(attrId, EvaluateModifiers(attrId)));
			if (CharacterAttributeTypes.attrsCurrentValueClamp.TryGetValue(attrId, out var value))
			{
				num = Math.Min(num, value);
			}
			if (Array.IndexOf(CharacterAttributeTypes.attrsNotClampZero, attrId) < 0)
			{
				num = Math.Max(num, 0f);
			}
			int num2 = (int)attrId;
			if (CurrentValues[num2] != num)
			{
				CurrentValues[num2] = num;
			}
		}
	}

	public AttributeSnapshot TakeSnapshot()
	{
		AttributeSnapshot attributeSnapshot = new AttributeSnapshot();
		Array.Copy(BaseValues, attributeSnapshot.BaseValues, 143);
		Array.Copy(CurrentValues, attributeSnapshot.CurrentValues, 143);
		return attributeSnapshot;
	}

	public int AddModifier(EAttributeType attrId, CharacterAttributeTypes.IModifier modifier)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected I4, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (!IsWritableAttribute(attrId))
		{
			return -1;
		}
		if ((int)attrId <= 0 || (int)attrId >= 143)
		{
			return -1;
		}
		if (CharacterAttributeTypes.stateAttributeIds.Contains(attrId))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "禁止给状态属性添加Modifier（状态属性CurrentValue直接取BaseValue，Modifier不会生效）", new ReadOnlySpan<(string, object)>(("attrId", (object)attrId)));
		}
		int num = (int)attrId;
		int num2 = ModifierHandleGenerator++;
		ModifierLists[num] = ModifierLists[num] ?? new Dictionary<int, CharacterAttributeTypes.IModifier>();
		ModifierLists[num][num2] = modifier;
		float oldValue = CurrentValues[num];
		UpdateCurrentValue(attrId);
		float newValue = CurrentValues[num];
		DispatchCurrentValueEvent(attrId, newValue, oldValue);
		return num2;
	}

	public void RemoveModifier(EAttributeType attrId, int handle)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)attrId;
		if (ModifierLists[num] != null && ModifierLists[num].Remove(handle))
		{
			float oldValue = CurrentValues[num];
			UpdateCurrentValue(attrId);
			float newValue = CurrentValues[num];
			DispatchCurrentValueEvent(attrId, newValue, oldValue);
		}
	}

	public virtual void CollectModifiers(EAttributeType attrId, List<CharacterAttributeTypes.IModifier> output)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, CharacterAttributeTypes.IModifier> dictionary = ModifierLists[attrId];
		if (dictionary == null)
		{
			return;
		}
		foreach (CharacterAttributeTypes.IModifier value in dictionary.Values)
		{
			output.Add(value);
		}
	}

	private float EvaluateModifiers(EAttributeType attrId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)attrId;
		float num2 = BaseValues[num];
		if (ModifierLists[num] == null)
		{
			return num2;
		}
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 1f;
		bool flag = CheckIfNeedAdvanceMultiply(attrId);
		ModifierScratch.Clear();
		CollectModifiers(attrId, ModifierScratch);
		foreach (CharacterAttributeTypes.IModifier item in ModifierScratch)
		{
			if (!(item is CharacterAttributeTypes.AttributeModifier attributeModifier))
			{
				continue;
			}
			float num6 = 0f;
			switch (attributeModifier.Type)
			{
			case ECalculationPolicyType.AddValue:
				num6 = attributeModifier.Value1;
				break;
			case ECalculationPolicyType.AddRate:
				num4 += attributeModifier.Value1;
				break;
			case ECalculationPolicyType.AddFromAttr:
			case ECalculationPolicyType.OverrideFromAttr:
			case ECalculationPolicyType.AddFromAttrRate:
			{
				float num7 = attributeModifier.SnapshotSource.GetValueOrDefault();
				if (num7 == 0f)
				{
					object attrSet;
					if (attributeModifier.SourceEntity != 0L)
					{
						EntityHandle? entity = CreatureModel.Instance.GetEntity(attributeModifier.SourceEntity);
						if (entity == null)
						{
							attrSet = null;
						}
						else
						{
							WorldEntity? entity2 = entity.Entity;
							attrSet = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseAttributeComponent>() : null);
						}
					}
					else
					{
						attrSet = this;
					}
					num7 = AbilityUtils.GetAttrValue((IAttributeSet?)attrSet, attributeModifier.SourceAttributeId, attributeModifier.SourceCalculationType);
				}
				float valueOrDefault = attributeModifier.Min.GetValueOrDefault();
				if (valueOrDefault != 0f)
				{
					num7 -= valueOrDefault;
					if (num7 <= 0f)
					{
						break;
					}
				}
				float valueOrDefault2 = attributeModifier.Ratio.GetValueOrDefault();
				if (valueOrDefault2 != 0f)
				{
					num7 /= valueOrDefault2;
					if (attributeModifier.FloorAfterRatio)
					{
						num7 = (float)Math.Floor(num7);
					}
				}
				if (attributeModifier.Type == ECalculationPolicyType.AddFromAttrRate)
				{
					num4 += num7 * attributeModifier.Value1 * 0.0001f;
					break;
				}
				num6 = num7 * attributeModifier.Value1 * 0.0001f + attributeModifier.Value2;
				float valueOrDefault3 = attributeModifier.Max.GetValueOrDefault();
				if (valueOrDefault3 != 0f && num6 > valueOrDefault3)
				{
					num6 = valueOrDefault3;
				}
				if (attributeModifier.Type != ECalculationPolicyType.OverrideFromAttr)
				{
					break;
				}
				return num6;
			}
			case ECalculationPolicyType.OverrideValue:
				return attributeModifier.Value1;
			case ECalculationPolicyType.AdvancedMultiplyMagnitude1:
				num5 *= attributeModifier.Value1 * 0.0001f;
				break;
			}
			if (num6 != 0f)
			{
				if (!flag)
				{
					num3 += num6;
				}
				else
				{
					num5 *= num6 * 0.0001f + 1f;
				}
			}
		}
		return (float)Math.Floor((num2 * (num4 * 0.0001f + 1f) + num3) * num5);
	}

	public void SyncRecoverPropFromServer(EAttributeType attrId, float currentValue, float maxValue, float speed, double deltaTime)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (!CharacterAttributeTypes.attrsAutoRecoverSpeedMap.TryGetValue(attrId, out var value) || !CharacterAttributeTypes.attrsAutoRecoverMaxMap.TryGetValue(attrId, out var value2))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)36, "自动属性未注册", new ReadOnlySpan<(string, object)>(("属性", (object)attrId)));
			return;
		}
		SyncValueFromServer(value, speed, speed);
		SyncValueFromServer(value2, maxValue, maxValue);
		float num = (float)((double)currentValue + (double)speed * deltaTime * 0.0010000000474974513);
		SyncValueFromServer(attrId, num, num);
	}

	public void AutoRecoverAttr(float deltaTime)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		float flowTimeDilation = Time.Instance.FlowTimeDilation;
		float num = deltaTime * flowTimeDilation * 0.001f;
		foreach (KeyValuePair<EAttributeType, EAttributeType> item in CharacterAttributeTypes.attrsAutoRecoverSpeedMap)
		{
			EAttributeType key = item.Key;
			EAttributeType value = item.Value;
			float currentValue = GetCurrentValue(value);
			if (currentValue != 0f)
			{
				float num2 = currentValue * num + (AutoRecoverFractions.TryGetValue(key, out var value2) ? value2 : 0f);
				float num3 = (float)Math.Floor(num2);
				AutoRecoverFractions[key] = num2 - num3;
				if (num3 != 0f)
				{
					AddBaseValue(key, num3);
				}
			}
		}
	}

	protected int AddBoundsLocker(EAttributeType attrId, IBoundsLocker locker, int lockerHandle)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsWritableAttribute(attrId))
		{
			return -1;
		}
		if (!BoundsLockerMap.TryGetValue(attrId, out Dictionary<int, IBoundsLocker> value))
		{
			value = new Dictionary<int, IBoundsLocker>();
			BoundsLockerMap[attrId] = value;
		}
		if (value.ContainsKey(lockerHandle))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("attrId", attrId);
			buffer[1] = ("handle", lockerHandle);
			instance.Error((ELogModule)35, (ELogAuthor)23, "重复添加属性BoundsLock", (ReadOnlySpan<(string, object)>)buffer);
			return lockerHandle;
		}
		value[lockerHandle] = locker;
		SetBaseValue(attrId, BaseValues[attrId]);
		return lockerHandle;
	}

	public bool RemoveBoundsLocker(EAttributeType attrId, int lockerHandle)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!BoundsLockerMap.TryGetValue(attrId, out Dictionary<int, IBoundsLocker> value))
		{
			return false;
		}
		if (value.Remove(lockerHandle))
		{
			SetBaseValue(attrId, BaseValues[attrId]);
			return true;
		}
		return false;
	}

	public bool UpdateBoundsLocker(EAttributeIntervalLockType lockType, int lockerHandle, EAttributeType attrId, float percent, float offset)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (!BoundsLockerMap.TryGetValue(attrId, out Dictionary<int, IBoundsLocker> value))
		{
			return false;
		}
		if (!value.TryGetValue(lockerHandle, out var value2))
		{
			return false;
		}
		float num = (CharacterAttributeTypes.stateAttributeIds.Contains(attrId) ? percent : 0f);
		if (lockType == EAttributeIntervalLockType.UpperBoundLock)
		{
			value2.LockUpperBounds = true;
			value2.LockLowerBounds = false;
			value2.UpperPercent = num;
			value2.UpperOffset = offset;
			value2.LowerPercent = 0f;
			value2.LowerOffset = 0f;
		}
		else
		{
			value2.LockUpperBounds = false;
			value2.LockLowerBounds = true;
			value2.UpperPercent = (CharacterAttributeTypes.stateAttributeIds.Contains(attrId) ? 10000 : 0);
			value2.UpperOffset = 0f;
			value2.LowerPercent = num;
			value2.LowerOffset = offset;
		}
		SetBaseValue(attrId, BaseValues[attrId]);
		return true;
	}

	public virtual void CollectBoundsLockers(EAttributeType attrId, List<IBoundsLocker> output)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!BoundsLockerMap.TryGetValue(attrId, out Dictionary<int, IBoundsLocker> value))
		{
			return;
		}
		foreach (IBoundsLocker value2 in value.Values)
		{
			output.Add(value2);
		}
	}

	private float RefreshBounds(EAttributeType attrId, float baseValue, float maxValue)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		float val = baseValue;
		float? num = null;
		float val2 = maxValue;
		BoundsLockerScratch.Clear();
		CollectBoundsLockers(attrId, BoundsLockerScratch);
		foreach (IBoundsLocker item in BoundsLockerScratch)
		{
			if (item.LockLowerBounds)
			{
				float num2 = (float)((double)item.LowerPercent * (double)maxValue / 10000.0 + (double)item.LowerOffset);
				num = Math.Max(num ?? num2, num2);
			}
			if (item.LockUpperBounds)
			{
				float val3 = (float)((double)item.UpperPercent * (double)maxValue / 10000.0 + (double)item.UpperOffset);
				val2 = Math.Min(val2, val3);
			}
		}
		if (num.HasValue)
		{
			val = Math.Max(num.Value, val);
		}
		return Math.Min(val2, val);
	}

	public void AddIntervalLock(EAttributeIntervalLockType lockType, int handleId, EAttributeType attributeId, float percent, float offset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if ((int)attributeId != 3)
		{
			float num = (CharacterAttributeTypes.stateAttributeIds.Contains(attributeId) ? percent : 0f);
			BoundsLocker boundsLocker = new BoundsLocker
			{
				LockUpperBounds = true,
				LockLowerBounds = false,
				UpperPercent = num,
				UpperOffset = offset,
				LowerPercent = 0f,
				LowerOffset = 0f
			};
			BoundsLocker boundsLocker2 = new BoundsLocker
			{
				LockUpperBounds = false,
				LockLowerBounds = true,
				UpperPercent = (CharacterAttributeTypes.stateAttributeIds.Contains(attributeId) ? 10000 : 0),
				UpperOffset = 0f,
				LowerPercent = num,
				LowerOffset = offset
			};
			BoundsLocker locker = ((lockType == EAttributeIntervalLockType.UpperBoundLock) ? boundsLocker : boundsLocker2);
			AddBoundsLocker(attributeId, locker, handleId);
		}
	}

	public void RemoveIntervalLock(EAttributeIntervalLockType lockType, int handleId, EAttributeType attributeId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RemoveBoundsLocker(attributeId, handleId);
	}

	public void AddAttributeValueLock(int handleId, EAttributeType attributeId, float percent, float offset)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		float num = (CharacterAttributeTypes.stateAttributeIds.Contains(attributeId) ? percent : 0f);
		BoundsLocker locker = new BoundsLocker
		{
			LockUpperBounds = true,
			LockLowerBounds = true,
			UpperPercent = num,
			UpperOffset = offset,
			LowerPercent = num,
			LowerOffset = offset
		};
		AddBoundsLocker(attributeId, locker, handleId);
	}

	public void RemoveAttributeValueLock(int handleId, EAttributeType attributeId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RemoveBoundsLocker(attributeId, handleId);
	}

	private float RefreshNonStateBounds(EAttributeType attrId, float originValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!BoundsLockerMap.TryGetValue(attrId, out Dictionary<int, IBoundsLocker> value) || value.Count == 0)
		{
			return originValue;
		}
		float num = originValue;
		float? num2 = null;
		float? num3 = null;
		BoundsLockerScratch.Clear();
		CollectBoundsLockers(attrId, BoundsLockerScratch);
		foreach (IBoundsLocker item in BoundsLockerScratch)
		{
			if (item.LockLowerBounds)
			{
				float lowerOffset = item.LowerOffset;
				num2 = Math.Max(num2 ?? lowerOffset, lowerOffset);
			}
			if (item.LockUpperBounds)
			{
				float upperOffset = item.UpperOffset;
				num3 = Math.Min(num3 ?? upperOffset, upperOffset);
			}
		}
		if (num2.HasValue)
		{
			num = Math.Max(num2.Value, num);
		}
		if (num3.HasValue)
		{
			num = Math.Min(num3.Value, num);
		}
		return num;
	}

	public void AddListener(EAttributeType attrId, Action<EAttributeType, float, float> callback, string? profileLabel = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentValueListenerMap.TryGetValue(attrId, out HashSet<Action<EAttributeType, float, float>> value))
		{
			value = new HashSet<Action<EAttributeType, float, float>>();
			CurrentValueListenerMap[attrId] = value;
		}
		value.Add(callback);
	}

	public void AddListeners(EAttributeType[] attrIds, Action<EAttributeType, float, float> callback, string? profileLabel = null)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		foreach (EAttributeType attrId in attrIds)
		{
			AddListener(attrId, callback, profileLabel);
		}
	}

	public bool RemoveListener(EAttributeType attrId, Action<EAttributeType, float, float> callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentValueListenerMap.TryGetValue(attrId, out HashSet<Action<EAttributeType, float, float>> value))
		{
			return false;
		}
		value.Remove(callback);
		return true;
	}

	public void RemoveListeners(EAttributeType[] attrIds, Action<EAttributeType, float, float> callback)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		foreach (EAttributeType attrId in attrIds)
		{
			RemoveListener(attrId, callback);
		}
	}

	public void AddGeneralListener(Action<EAttributeType, float, float> listener)
	{
		AnyCurrentValueListenerSet.Add(listener);
	}

	public void RemoveGeneralListener(Action<EAttributeType, float, float> listener)
	{
		AnyCurrentValueListenerSet.Remove(listener);
	}

	public void DispatchCurrentValueEvent(EAttributeType attrId, float newValue, float oldValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (oldValue != newValue)
		{
			DispatchCurrentValueEventImplement(attrId, newValue, oldValue);
		}
	}

	protected virtual void DispatchCurrentValueEventImplement(EAttributeType attrId, float newValue, float oldValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Action<EAttributeType, float, float>[] array2;
		if (CurrentValueListenerMap.TryGetValue(attrId, out HashSet<Action<EAttributeType, float, float>> value))
		{
			if (!StatCurrentAttrEventMap.TryGetValue(attrId, out Stat value2))
			{
				value2 = Stat.CreateNoFlameGraph($"CurrentAttr#{attrId} event", "STATGROUP_KuroBattle", "");
				StatCurrentAttrEventMap[attrId] = value2;
			}
			Action<EAttributeType, float, float>[] array = new Action<EAttributeType, float, float>[value.Count];
			value.CopyTo(array);
			array2 = array;
			foreach (Action<EAttributeType, float, float> action in array2)
			{
				if (value.Contains(action))
				{
					try
					{
						action(attrId, newValue, oldValue);
					}
					catch (Exception e)
					{
						CombatLog.Instance.ErrorWithStack(CombatLog.EDebugModule.Attribute, ((EntityComponent)this).Entity, "属性回调异常", e, ("属性", (object)attrId));
					}
				}
			}
		}
		Action<EAttributeType, float, float>[] array3 = new Action<EAttributeType, float, float>[AnyCurrentValueListenerSet.Count];
		AnyCurrentValueListenerSet.CopyTo(array3);
		array2 = array3;
		foreach (Action<EAttributeType, float, float> action2 in array2)
		{
			if (AnyCurrentValueListenerSet.Contains(action2))
			{
				try
				{
					action2(attrId, newValue, oldValue);
				}
				catch (Exception e2)
				{
					CombatLog.Instance.ErrorWithStack(CombatLog.EDebugModule.Attribute, ((EntityComponent)this).Entity, "全局属性回调异常", e2, ("属性", (object)attrId));
				}
			}
		}
	}

	public bool CheckIfNeedAdvanceMultiply(EAttributeType attributeId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((int)attributeId <= 87)
		{
			if ((int)attributeId == 12 || (int)attributeId == 87)
			{
				goto IL_0022;
			}
		}
		else if ((int)attributeId == 107 || (int)attributeId == 113 || attributeId - 115 <= 1)
		{
			goto IL_0022;
		}
		return false;
		IL_0022:
		return true;
	}

	public string GetDebugString()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		for (int i = 1; i < 143; i++)
		{
			EAttributeType value = (EAttributeType)i;
			if (BaseValues[i] != 0f || CurrentValues[i] != 0f)
			{
				list.Add($"{value} {BaseValues[i]} {CurrentValues[i]}");
			}
		}
		return string.Join("|", list);
	}

	public string GetLockDebugString(string[] filters)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		foreach (KeyValuePair<EAttributeType, Dictionary<int, IBoundsLocker>> item in BoundsLockerMap)
		{
			EAttributeType key = item.Key;
			Dictionary<int, IBoundsLocker> value = item.Value;
			bool flag = CharacterAttributeTypes.stateAttributeIds.Contains(key);
			foreach (KeyValuePair<int, IBoundsLocker> item2 in value)
			{
				int key2 = item2.Key;
				IBoundsLocker value2 = item2.Value;
				if (filters.Length != 0)
				{
					bool flag2 = false;
					foreach (string value3 in filters)
					{
						if (((int)key).ToString().StartsWith(value3))
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						continue;
					}
				}
				if (flag)
				{
					if (value2.LockLowerBounds)
					{
						text += $"属性:{key} 下限:{value2.LowerPercent / 100f}%+{value2.LowerOffset} handle:{key2}\n";
					}
					if (value2.LockUpperBounds)
					{
						text += $"属性:{key} 上限:{value2.UpperPercent / 100f}%+{value2.UpperOffset} handle:{key2}\n";
					}
				}
				else
				{
					if (value2.LockLowerBounds)
					{
						text += $"[非状态]属性:{key} 下限固定值:{value2.LowerOffset} handle:{key2}\n";
					}
					if (value2.LockUpperBounds)
					{
						text += $"[非状态]属性:{key} 上限固定值:{value2.UpperOffset} handle:{key2}\n";
					}
				}
			}
		}
		return text;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseAttributeComponent baseAttributeComponent = (BaseAttributeComponent)(object)componentTemplate;
		if (baseAttributeComponent.ModifierScratch != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ModifierScratch), "ModifierScratch"))
		{
			return false;
		}
		if (baseAttributeComponent.BoundsLockerScratch != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BoundsLockerScratch), "BoundsLockerScratch"))
		{
			return false;
		}
		if (baseAttributeComponent.BoundsLockerMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BoundsLockerMap), "BoundsLockerMap"))
		{
			return false;
		}
		if (baseAttributeComponent.AutoRecoverFractions != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AutoRecoverFractions), "AutoRecoverFractions"))
		{
			return false;
		}
		if (baseAttributeComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (baseAttributeComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (baseAttributeComponent.CurrentValueListenerMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentValueListenerMap), "CurrentValueListenerMap"))
		{
			return false;
		}
		if (baseAttributeComponent.AnyCurrentValueListenerSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<Action<EAttributeType, float, float>>(AnyCurrentValueListenerSet), "AnyCurrentValueListenerSet"))
		{
			return false;
		}
		return true;
	}
}
