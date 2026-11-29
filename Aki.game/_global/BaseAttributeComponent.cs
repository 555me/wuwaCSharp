using System;
using System.Collections.Generic;
using Aki.Protocol;

public class BaseAttributeComponent : EntityComponent, IAttributeSet, IStaticVariableResetter
{
	protected float[][] BaseValuesBySeg = CreateNumberSegContainer();

	protected float[][] CurrentValuesBySeg = CreateNumberSegContainer();

	protected Dictionary<int, CharacterAttributeTypes.IModifier>[][] ModifierListsBySeg = CreateModifierSegContainer();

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

	internal static float[][] CreateNumberSegContainer()
	{
		float[][] array = new float[CharacterAttributeTypes.SEGMENT_COUNT][];
		for (int i = 0; i < CharacterAttributeTypes.SEGMENT_COUNT; i++)
		{
			array[i] = new float[CharacterAttributeTypes.segmentLengths[i]];
		}
		return array;
	}

	private static Dictionary<int, CharacterAttributeTypes.IModifier>[][] CreateModifierSegContainer()
	{
		Dictionary<int, CharacterAttributeTypes.IModifier>[][] array = new Dictionary<int, CharacterAttributeTypes.IModifier>[CharacterAttributeTypes.SEGMENT_COUNT][];
		for (int i = 0; i < CharacterAttributeTypes.SEGMENT_COUNT; i++)
		{
			array[i] = new Dictionary<int, CharacterAttributeTypes.IModifier>[CharacterAttributeTypes.segmentLengths[i]];
		}
		return array;
	}

	protected float GetBaseRaw(EAttributeType attrId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		return BaseValuesBySeg[CharacterAttributeTypes.segmentOfAttr[(int)attrId]][CharacterAttributeTypes.localIndexOfAttr[(int)attrId]];
	}

	protected void SetBaseRaw(EAttributeType attrId, float value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		BaseValuesBySeg[CharacterAttributeTypes.segmentOfAttr[(int)attrId]][CharacterAttributeTypes.localIndexOfAttr[(int)attrId]] = value;
	}

	protected float GetCurrentRaw(EAttributeType attrId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		return CurrentValuesBySeg[CharacterAttributeTypes.segmentOfAttr[(int)attrId]][CharacterAttributeTypes.localIndexOfAttr[(int)attrId]];
	}

	protected void SetCurrentRaw(EAttributeType attrId, float value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		CurrentValuesBySeg[CharacterAttributeTypes.segmentOfAttr[(int)attrId]][CharacterAttributeTypes.localIndexOfAttr[(int)attrId]] = value;
	}

	protected Dictionary<int, CharacterAttributeTypes.IModifier>? GetModifierMap(EAttributeType attrId, bool createIfMissing = false)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected I4, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		int num = CharacterAttributeTypes.segmentOfAttr[(int)attrId];
		int num2 = CharacterAttributeTypes.localIndexOfAttr[(int)attrId];
		Dictionary<int, CharacterAttributeTypes.IModifier> dictionary = ModifierListsBySeg[num][num2];
		if ((dictionary == null) & createIfMissing)
		{
			dictionary = new Dictionary<int, CharacterAttributeTypes.IModifier>();
			ModifierListsBySeg[num][num2] = dictionary;
		}
		return dictionary;
	}

	protected override bool OnInit()
	{
		((EntityComponent)this).OnInit();
		CreatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		BuffComponent = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
		return true;
	}

	protected virtual IReadOnlyList<EAttributeType> GetActiveAttributeIds()
	{
		return CharacterAttributeTypes.allAttributeIds;
	}

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		BaseValuesBySeg = CreateNumberSegContainer();
		CurrentValuesBySeg = CreateNumberSegContainer();
		ModifierListsBySeg = CreateModifierSegContainer();
		foreach (EAttributeType activeAttributeId in GetActiveAttributeIds())
		{
			SetBaseRaw(activeAttributeId, 0f);
			SetCurrentRaw(activeAttributeId, 0f);
			GetModifierMap(activeAttributeId, createIfMissing: true);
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (IsWritableAttribute(attrId))
		{
			float num = value;
			float? maxValue = GetMaxValue(attrId);
			if (maxValue.HasValue && CharacterAttributeTypes.stateAttributeIds.Contains(attrId))
			{
				num = RefreshBounds(attrId, num, maxValue.Value);
			}
			if (Array.IndexOf(CharacterAttributeTypes.attrsNotClampZero, attrId) < 0)
			{
				num = Math.Max(num, 0f);
			}
			num = (float)Math.Floor(num);
			SetBaseRaw(attrId, num);
			float currentRaw = GetCurrentRaw(attrId);
			UpdateCurrentValue(attrId);
			float currentRaw2 = GetCurrentRaw(attrId);
			DispatchCurrentValueEvent(attrId, currentRaw2, currentRaw);
		}
	}

	public void AddBaseValue(EAttributeType attrId, float value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		SetBaseValue(attrId, GetBaseRaw(attrId) + value);
	}

	public float GetBaseValue(EAttributeType attrId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetBaseRaw(attrId);
	}

	public float GetCurrentValue(EAttributeType attrId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetCurrentRaw(attrId);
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if (IsLocalAttribute(attrId))
		{
			return;
		}
		int num = (int)attrId;
		if (!CharacterAttributeTypes.IsValidAttributeId(attrId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataComponent?.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureDataComponent?.GetPbDataId());
			buffer[2] = ("AttributeType", num);
			buffer[3] = ("BaseValue", baseValue);
			buffer[4] = ("CurrentValue", currentValue);
			instance.Warn((ELogModule)35, (ELogAuthor)36, "[属性同步]服务端下发越界属性Id，已跳过", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (GetBaseRaw(attrId) != baseValue)
		{
			SetBaseRaw(attrId, baseValue);
			AutoRecoverFractions.Remove(attrId);
		}
		float currentRaw = GetCurrentRaw(attrId);
		SetCurrentRaw(attrId, currentValue);
		DispatchCurrentValueEvent(attrId, currentValue, currentRaw);
		if (CharacterAttributeTypes.AttributeIdsMaxToAttrId.TryGetValue(attrId, out var value))
		{
			SetBaseValue(value, GetBaseRaw(value));
		}
	}

	public virtual void UpdateCurrentValue(EAttributeType attrId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (IsWritableAttribute(attrId))
		{
			float num = (CharacterAttributeTypes.stateAttributeIds.Contains(attrId) ? GetBaseRaw(attrId) : RefreshNonStateBounds(attrId, EvaluateModifiers(attrId)));
			if (CharacterAttributeTypes.attrsCurrentValueClamp.TryGetValue(attrId, out var value))
			{
				num = Math.Min(num, value);
			}
			if (Array.IndexOf(CharacterAttributeTypes.attrsNotClampZero, attrId) < 0)
			{
				num = Math.Max(num, 0f);
			}
			if (GetCurrentRaw(attrId) != num)
			{
				SetCurrentRaw(attrId, num);
			}
		}
	}

	public AttributeSnapshot TakeSnapshot()
	{
		AttributeSnapshot attributeSnapshot = new AttributeSnapshot();
		attributeSnapshot.CopyFrom(BaseValuesBySeg, CurrentValuesBySeg);
		return attributeSnapshot;
	}

	public int AddModifier(EAttributeType attrId, CharacterAttributeTypes.IModifier modifier)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!IsWritableAttribute(attrId))
		{
			return -1;
		}
		if (!CharacterAttributeTypes.IsValidAttributeId(attrId))
		{
			return -1;
		}
		if (CharacterAttributeTypes.stateAttributeIds.Contains(attrId))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "禁止给状态属性添加Modifier（状态属性CurrentValue直接取BaseValue，Modifier不会生效）", new ReadOnlySpan<(string, object)>(("attrId", (object)attrId)));
		}
		int num = ModifierHandleGenerator++;
		GetModifierMap(attrId, createIfMissing: true)[num] = modifier;
		float currentRaw = GetCurrentRaw(attrId);
		UpdateCurrentValue(attrId);
		float currentRaw2 = GetCurrentRaw(attrId);
		DispatchCurrentValueEvent(attrId, currentRaw2, currentRaw);
		return num;
	}

	public void RemoveModifier(EAttributeType attrId, int handle)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, CharacterAttributeTypes.IModifier> modifierMap = GetModifierMap(attrId);
		if (modifierMap != null && modifierMap.Remove(handle))
		{
			float currentRaw = GetCurrentRaw(attrId);
			UpdateCurrentValue(attrId);
			float currentRaw2 = GetCurrentRaw(attrId);
			DispatchCurrentValueEvent(attrId, currentRaw2, currentRaw);
		}
	}

	public virtual void CollectModifiers(EAttributeType attrId, List<CharacterAttributeTypes.IModifier> output)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, CharacterAttributeTypes.IModifier> modifierMap = GetModifierMap(attrId);
		if (modifierMap == null)
		{
			return;
		}
		foreach (CharacterAttributeTypes.IModifier value in modifierMap.Values)
		{
			output.Add(value);
		}
	}

	private float EvaluateModifiers(EAttributeType attrId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		float baseRaw = GetBaseRaw(attrId);
		if (GetModifierMap(attrId) == null)
		{
			return baseRaw;
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 1f;
		bool flag = CheckIfNeedAdvanceMultiply(attrId);
		ModifierScratch.Clear();
		CollectModifiers(attrId, ModifierScratch);
		foreach (CharacterAttributeTypes.IModifier item in ModifierScratch)
		{
			if (!(item is CharacterAttributeTypes.AttributeModifier attributeModifier))
			{
				continue;
			}
			float num4 = 0f;
			switch (attributeModifier.Type)
			{
			case ECalculationPolicyType.AddValue:
				num4 = attributeModifier.Value1;
				break;
			case ECalculationPolicyType.AddRate:
				num2 += attributeModifier.Value1;
				break;
			case ECalculationPolicyType.AddFromAttr:
			case ECalculationPolicyType.OverrideFromAttr:
			case ECalculationPolicyType.AddFromAttrRate:
			{
				float num5 = attributeModifier.SnapshotSource.GetValueOrDefault();
				if (num5 == 0f)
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
					num5 = AbilityUtils.GetAttrValue((IAttributeSet?)attrSet, attributeModifier.SourceAttributeId, attributeModifier.SourceCalculationType);
				}
				float valueOrDefault = attributeModifier.Min.GetValueOrDefault();
				if (valueOrDefault != 0f)
				{
					num5 -= valueOrDefault;
					if (num5 <= 0f)
					{
						break;
					}
				}
				float valueOrDefault2 = attributeModifier.Ratio.GetValueOrDefault();
				if (valueOrDefault2 != 0f)
				{
					num5 /= valueOrDefault2;
					if (attributeModifier.FloorAfterRatio)
					{
						num5 = (float)Math.Floor(num5);
					}
				}
				if (attributeModifier.Type == ECalculationPolicyType.AddFromAttrRate)
				{
					num2 += num5 * attributeModifier.Value1 * 0.0001f;
					break;
				}
				num4 = num5 * attributeModifier.Value1 * 0.0001f + attributeModifier.Value2;
				float valueOrDefault3 = attributeModifier.Max.GetValueOrDefault();
				if (valueOrDefault3 != 0f && num4 > valueOrDefault3)
				{
					num4 = valueOrDefault3;
				}
				if (attributeModifier.Type != ECalculationPolicyType.OverrideFromAttr)
				{
					break;
				}
				return num4;
			}
			case ECalculationPolicyType.OverrideValue:
				return attributeModifier.Value1;
			case ECalculationPolicyType.AdvancedMultiplyMagnitude1:
				num3 *= attributeModifier.Value1 * 0.0001f;
				break;
			}
			if (num4 != 0f)
			{
				if (!flag)
				{
					num += num4;
				}
				else
				{
					num3 *= num4 * 0.0001f + 1f;
				}
			}
		}
		return (float)Math.Floor((baseRaw * (num2 * 0.0001f + 1f) + num) * num3);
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
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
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
		SetBaseValue(attrId, GetBaseRaw(attrId));
		return lockerHandle;
	}

	public bool RemoveBoundsLocker(EAttributeType attrId, int lockerHandle)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!BoundsLockerMap.TryGetValue(attrId, out Dictionary<int, IBoundsLocker> value))
		{
			return false;
		}
		if (value.Remove(lockerHandle))
		{
			SetBaseValue(attrId, GetBaseRaw(attrId));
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
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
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
		SetBaseValue(attrId, GetBaseRaw(attrId));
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
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		foreach (EAttributeType activeAttributeId in GetActiveAttributeIds())
		{
			float baseRaw = GetBaseRaw(activeAttributeId);
			float currentRaw = GetCurrentRaw(activeAttributeId);
			if (baseRaw != 0f || currentRaw != 0f)
			{
				list.Add($"{activeAttributeId} {baseRaw} {currentRaw}");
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
		if (baseAttributeComponent.BaseValuesBySeg == null)
		{
			BaseValuesBySeg = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BaseValuesBySeg), "BaseValuesBySeg"))
		{
			return false;
		}
		if (baseAttributeComponent.CurrentValuesBySeg == null)
		{
			CurrentValuesBySeg = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentValuesBySeg), "CurrentValuesBySeg"))
		{
			return false;
		}
		if (baseAttributeComponent.ModifierListsBySeg == null)
		{
			ModifierListsBySeg = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ModifierListsBySeg), "ModifierListsBySeg"))
		{
			return false;
		}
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
