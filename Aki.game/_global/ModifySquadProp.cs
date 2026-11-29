using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ModifySquadProp(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected int AttributeId;

	protected EModifyType ModifyType;

	protected int RefAttributeId;

	protected ERefSource RefSource;

	protected ERefCalcType RefCalcType;

	protected EPropSystemType RefPropSystem;

	protected TransformRule TransformRuleData = new TransformRule();

	protected EPropSystemType PropSystem;

	protected float Magnitude;

	protected float Magnitude2;

	protected float PerStackValue;

	protected bool SnapshotOk;

	protected readonly Dictionary<long, List<int>> AppliedModifiers = new Dictionary<long, List<int>>();

	private bool ListeningTeamReady;

	protected bool HasBuffAuthority()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length < 2)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "ModifySquadProp 参数不足（至少需要 param0/param1）", new ReadOnlySpan<(string, object)>(("buffId", (object)BuffId)));
			return;
		}
		AttributeId = ParseIntOr(extraEffectParameters_, 0, 0);
		ModifyType = (EModifyType)ParseIntOr(extraEffectParameters_, 1, 0);
		RefAttributeId = ParseIntOr(extraEffectParameters_, 2, 0);
		RefSource = (ERefSource)ParseIntOr(extraEffectParameters_, 3, 0);
		RefCalcType = (ERefCalcType)ParseIntOr(extraEffectParameters_, 4, 0);
		RefPropSystem = (EPropSystemType)ParseIntOr(extraEffectParameters_, 5, 0);
		ParseTransformRule((extraEffectParameters_.Length > 6) ? extraEffectParameters_[6] : null);
		PropSystem = (EPropSystemType)ParseIntOr(extraEffectParameters_, 7, 0);
		Magnitude = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
		Magnitude2 = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
	}

	private static int ParseIntOr(string[] baseParams, int index, int defaultValue)
	{
		if (index < baseParams.Length && !string.IsNullOrEmpty(baseParams[index]))
		{
			return int.Parse(baseParams[index]);
		}
		return defaultValue;
	}

	protected void ParseTransformRule(string? rule)
	{
		string[] segments;
		if (!string.IsNullOrEmpty(rule))
		{
			segments = rule.Split('#');
			TransformRuleData = new TransformRule
			{
				LowerLimit = ParseNum(0),
				Ratio = ParseNum(1),
				UpperLimit = ParseNum(2),
				IsFloor = ((3 < segments.Length && !string.IsNullOrEmpty(segments[3])) ? new bool?(int.Parse(segments[3]) == 1) : ((bool?)null))
			};
		}
		float? ParseNum(int idx)
		{
			if (idx >= segments.Length || string.IsNullOrEmpty(segments[idx]))
			{
				return null;
			}
			return float.Parse(segments[idx]);
		}
	}

	public override void OnCreated()
	{
		if (HasBuffAuthority())
		{
			SceneTeamModel instance = SceneTeamModel.Instance;
			if (instance != null && instance.IsTeamReady)
			{
				SnapshotAndApply();
				return;
			}
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnTeamReady);
			ListeningTeamReady = true;
			Log.Instance.Info((ELogModule)35, (ELogAuthor)103, $"[SquadProp] OnCreated 编队未就绪，注册监听等待就绪后施加 buffId={BuffId}", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnTeamReady()
	{
		SceneTeamModel instance = SceneTeamModel.Instance;
		if (instance != null && instance.IsTeamReady)
		{
			UnregisterTeamReadyListener();
			Log.Instance.Info((ELogModule)35, (ELogAuthor)103, $"[SquadProp] OnTeamReady 编队就绪，开始补施加 buffId={BuffId}", default(ReadOnlySpan<(string, object)>));
			SnapshotAndApply();
		}
	}

	private void SnapshotAndApply()
	{
		if (!SnapshotOk && HasBuffAuthority())
		{
			float? num = CalcPerStackValue();
			if (!num.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("buffId", BuffId);
				buffer[1] = ("refAttrId", RefAttributeId);
				buffer[2] = ("refSource", RefSource);
				instance.Warn((ELogModule)35, (ELogAuthor)103, "[SquadProp] 基于属性快照失败，跳过施加", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			PerStackValue = num.Value;
			SnapshotOk = true;
			int num2 = Buff?.StackCount ?? 1;
			Log.Instance.Info((ELogModule)35, (ELogAuthor)103, $"[SquadProp] SnapshotAndApply 生效 buffId={BuffId} 单层值={PerStackValue} 层数={num2} | {GetDebugEffectString()}", default(ReadOnlySpan<(string, object)>));
			ApplyDeltaModifier(PerStackValue * (float)num2);
		}
	}

	private void UnregisterTeamReadyListener()
	{
		if (ListeningTeamReady)
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnTeamReady);
			ListeningTeamReady = false;
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnStackIncreased(int newCount, int oldCount, long? instigatorId)
	{
		RefreshByStack(newCount, oldCount);
	}

	public override void OnStackDecreased(int newCount, int oldCount, bool bPremature)
	{
		RefreshByStack(newCount, oldCount);
	}

	public override void OnRemoved(bool bPremature)
	{
		UnregisterTeamReadyListener();
		RemoveFromTargets();
	}

	protected void RefreshByStack(int newCount, int oldCount)
	{
		if (SnapshotOk && HasBuffAuthority() && newCount != oldCount)
		{
			ApplyDeltaModifier(PerStackValue * (float)(newCount - oldCount));
		}
	}

	protected float? CalcPerStackValue()
	{
		if (!IsRefAttributeMode())
		{
			return Magnitude;
		}
		float? num = SnapshotRefAttribute();
		if (!num.HasValue)
		{
			return null;
		}
		float num2 = ApplyTransformRule(num.Value) * (Magnitude * 0.0001f) + Magnitude2;
		float? upperLimit = TransformRuleData.UpperLimit;
		if (upperLimit.HasValue && upperLimit.Value > 0f)
		{
			num2 = Math.Min(num2, upperLimit.Value);
		}
		if (ModifyType == EModifyType.MultiPercent)
		{
			num2 *= 0.0001f;
		}
		return num2;
	}

	protected float ApplyTransformRule(float snapshot)
	{
		TransformRule transformRuleData = TransformRuleData;
		if (!transformRuleData.LowerLimit.HasValue || transformRuleData.LowerLimit.Value < 0f)
		{
			return snapshot;
		}
		float num = Math.Max(0f, snapshot - transformRuleData.LowerLimit.Value);
		if (transformRuleData.Ratio.HasValue && transformRuleData.Ratio.Value >= 1f)
		{
			num /= transformRuleData.Ratio.Value;
			if (transformRuleData.IsFloor == true)
			{
				num = (float)Math.Floor(num);
			}
		}
		return num;
	}

	protected bool IsRefAttributeMode()
	{
		if (ModifyType != EModifyType.AddAttribute && ModifyType != EModifyType.OverrideAttribute)
		{
			return ModifyType == EModifyType.MultiPercent;
		}
		return true;
	}

	protected float? SnapshotRefAttribute()
	{
		Entity val = (Entity)(object)((RefSource != ERefSource.Instigator) ? ((WorldEntity?)(object)OwnerEntity) : InstigatorEntity?.Entity);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, $"[SquadProp] SnapshotRefAttribute 来源实体缺失 buffId={BuffId} 来源={RefSource}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (RefPropSystem == EPropSystemType.Squad)
		{
			Entity? squadEntityOf = GetSquadEntityOf(val);
			SquadPropComponent squadPropComponent = ((squadEntityOf != null) ? squadEntityOf.GetComponent<SquadPropComponent>() : null);
			if (squadPropComponent == null)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, $"[SquadProp] SnapshotRefAttribute 来源小队属性组件缺失 buffId={BuffId} 引用属性Id={RefAttributeId}", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return PickValue(squadPropComponent.GetBaseValue((ESquadAttributeType)RefAttributeId), squadPropComponent.GetCurrentValue((ESquadAttributeType)RefAttributeId));
		}
		BaseAttributeComponent baseAttributeComponent = val.CheckGetComponent<BaseAttributeComponent>();
		if (baseAttributeComponent == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, $"[SquadProp] SnapshotRefAttribute 来源角色属性组件缺失 buffId={BuffId} 引用属性Id={RefAttributeId}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return PickValue(baseAttributeComponent.GetBaseValue((EAttributeType)RefAttributeId), baseAttributeComponent.GetCurrentValue((EAttributeType)RefAttributeId));
	}

	protected float PickValue(float baseValue, float curValue)
	{
		return RefCalcType switch
		{
			ERefCalcType.Base => baseValue, 
			ERefCalcType.Current => curValue, 
			ERefCalcType.CurrentMinusBase => curValue - baseValue, 
			_ => baseValue, 
		};
	}

	protected void ApplyDeltaModifier(float value)
	{
		int attributeId = AttributeId;
		if (PropSystem == EPropSystemType.Squad)
		{
			Entity? obj = ((OwnerEntity != null) ? GetSquadEntityOf(OwnerEntity) : null);
			SquadPropComponent squadPropComponent = ((obj != null) ? obj.GetComponent<SquadPropComponent>() : null);
			long valueOrDefault = ((obj == null) ? ((long?)null) : obj.CheckGetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
			if (squadPropComponent != null && valueOrDefault > 0)
			{
				if (squadPropComponent.IsWritableAttribute((ESquadAttributeType)attributeId))
				{
					int num = squadPropComponent.AddModifier((ESquadAttributeType)attributeId, MakeSquadModifier(value));
					if (num >= 0)
					{
						PushHandle(valueOrDefault, num);
					}
				}
			}
			else
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, $"[SquadProp] ApplyDeltaModifier 小队目标缺失，未施加 buffId={BuffId} 属性Id={attributeId} squadComp={squadPropComponent != null} creatureId={valueOrDefault}", default(ReadOnlySpan<(string, object)>));
			}
			return;
		}
		Entity? exactOwnerEntity = ExactOwnerEntity;
		List<BaseAttributeComponent> list = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null)?.GetTargetComponents<BaseAttributeComponent>(EComponent.BaseAttributeComponent) ?? new List<BaseAttributeComponent>();
		if (list.Count == 0)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, $"[SquadProp] ApplyDeltaModifier 角色扇出目标为空，未施加 buffId={BuffId} 属性Id={attributeId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (BaseAttributeComponent item in list)
		{
			Entity entity = ((EntityComponent)item).Entity;
			long valueOrDefault2 = ((entity == null) ? ((long?)null) : entity.CheckGetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
			if (valueOrDefault2 > 0 && item.IsWritableAttribute((EAttributeType)attributeId))
			{
				int num2 = item.AddModifier((EAttributeType)attributeId, MakeCharacterModifier(value));
				if (num2 >= 0)
				{
					PushHandle(valueOrDefault2, num2);
				}
			}
		}
	}

	protected void PushHandle(long key, int handle)
	{
		if (AppliedModifiers.TryGetValue(key, out List<int> value))
		{
			value.Add(handle);
			return;
		}
		AppliedModifiers[key] = new List<int> { handle };
	}

	protected void RemoveFromTargets()
	{
		foreach (KeyValuePair<long, List<int>> appliedModifier in AppliedModifiers)
		{
			foreach (int item in appliedModifier.Value)
			{
				RemoveOneHandle(appliedModifier.Key, item);
			}
		}
		AppliedModifiers.Clear();
	}

	protected void RemoveOneHandle(long key, int handle)
	{
		if (PropSystem == EPropSystemType.Squad)
		{
			object obj;
			if (OwnerEntity == null)
			{
				obj = null;
			}
			else
			{
				Entity? squadEntityOf = GetSquadEntityOf(OwnerEntity);
				obj = ((squadEntityOf != null) ? squadEntityOf.GetComponent<SquadPropComponent>() : null);
			}
			SquadPropComponent squadPropComponent = (SquadPropComponent)obj;
			if (squadPropComponent != null && ((EntityComponent)squadPropComponent).Valid)
			{
				squadPropComponent.RemoveModifier((ESquadAttributeType)AttributeId, handle);
				return;
			}
			Log.Instance.Info((ELogModule)35, (ELogAuthor)103, $"[SquadProp] RemoveOneHandle 小队组件已失效，跳过移除 buffId={BuffId} 属性Id={AttributeId} handle={handle}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CreatureModel instance = CreatureModel.Instance;
		object obj2;
		if (instance == null)
		{
			obj2 = null;
		}
		else
		{
			EntityHandle? entity = instance.GetEntity(key);
			if (entity == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj2 = ((entity2 != null) ? ((Entity)entity2).CheckGetComponent<BaseAttributeComponent>() : null);
			}
		}
		BaseAttributeComponent baseAttributeComponent = (BaseAttributeComponent)obj2;
		if (baseAttributeComponent != null && ((EntityComponent)baseAttributeComponent).Valid)
		{
			baseAttributeComponent.RemoveModifier((EAttributeType)AttributeId, handle);
			return;
		}
		Log.Instance.Info((ELogModule)35, (ELogAuthor)103, $"[SquadProp] RemoveOneHandle 角色组件已失效，跳过移除 buffId={BuffId} 属性Id={AttributeId} handle={handle} creatureId={key}", default(ReadOnlySpan<(string, object)>));
	}

	protected ISquadModifier MakeSquadModifier(float value)
	{
		switch (ModifyType)
		{
		case EModifyType.AddPercent:
		case EModifyType.MultiPercent:
			return new SquadAddRateModifier
			{
				Value = value
			};
		case EModifyType.Override:
		case EModifyType.OverrideAttribute:
			return new SquadOverrideModifier
			{
				Value = value
			};
		default:
			return new SquadAddValueModifier
			{
				Value = value
			};
		}
	}

	protected CharacterAttributeTypes.IModifier MakeCharacterModifier(float value)
	{
		switch (ModifyType)
		{
		case EModifyType.AddPercent:
		case EModifyType.MultiPercent:
			return new CharacterAttributeTypes.AttributeModifier
			{
				Type = ECalculationPolicyType.AddRate,
				Value1 = value
			};
		case EModifyType.Override:
		case EModifyType.OverrideAttribute:
			return new CharacterAttributeTypes.AttributeModifier
			{
				Type = ECalculationPolicyType.OverrideValue,
				Value1 = value
			};
		default:
			return new CharacterAttributeTypes.AttributeModifier
			{
				Type = ECalculationPolicyType.AddValue,
				Value1 = value
			};
		}
	}

	protected Entity? GetSquadEntityOf(Entity entity)
	{
		int num = entity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		if (num <= 0)
		{
			return null;
		}
		return (Entity?)(object)FormationDataController.Instance.GetPlayerEntity(num);
	}

	public override string GetDebugEffectString()
	{
		string value = ((PropSystem == EPropSystemType.Squad) ? "小队共享属性" : "角色属性");
		string value2 = ModifyType switch
		{
			EModifyType.Add => "加", 
			EModifyType.AddPercent => "乘", 
			EModifyType.AddAttribute => "基于属性加", 
			EModifyType.Override => "覆盖", 
			EModifyType.OverrideAttribute => "基于属性覆盖", 
			EModifyType.MultiPercent => "基于属性乘", 
			_ => $"未知({ModifyType})", 
		};
		int value3 = Buff?.StackCount ?? 1;
		string text = $"修改{value}[{AttributeId}] 方式[{value2}] 单层值{PerStackValue} 层数{value3}";
		if (IsRefAttributeMode())
		{
			string value4 = ((RefSource == ERefSource.Instigator) ? "施加者" : "持有者");
			string value5 = ((RefPropSystem == EPropSystemType.Squad) ? "小队" : "角色");
			text += $" 基于{value4}{value5}属性[{RefAttributeId}](系数{Magnitude}/万,常数{Magnitude2})";
		}
		return text;
	}
}
