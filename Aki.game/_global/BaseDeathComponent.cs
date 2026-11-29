using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class BaseDeathComponent : EntityComponent
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ECharacterDeathMontageType, string> DeathMontagePathMap = new Dictionary<ECharacterDeathMontageType, string>
	{
		{
			ECharacterDeathMontageType.Die,
			"AM_Death"
		},
		{
			ECharacterDeathMontageType.DieInWater,
			"AM_Death_InWater"
		},
		{
			ECharacterDeathMontageType.DieInAir,
			"AM_Death_InAir"
		},
		{
			ECharacterDeathMontageType.DieFalling,
			"AM_Death_Falling"
		}
	};

	protected bool IsDeadInternal;

	protected bool IsDyingInternal;

	protected bool IsLossDyingInternal;

	protected BaseMontageComponent? MontageComponent;

	protected PawnTimeScaleComponent? TimeScaleComponent;

	private readonly Dictionary<ECharacterDeathMontageType, UAnimMontage> DeathMontageMap = new Dictionary<ECharacterDeathMontageType, UAnimMontage>();

	private int ReplaceHandleId;

	private readonly Dictionary<ECharacterDeathMontageType, OrderedDictionary<int, string>> ReplaceDeathMontageMap = new Dictionary<ECharacterDeathMontageType, OrderedDictionary<int, string>>();

	private readonly OrderedDictionary<int, (int TagId, string TagName, string MontageName)> TagDeathMontageConfigMap = new OrderedDictionary<int, (int, string, string)>();

	private int TagReplaceHandleId;

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		MontageComponent = ((EntityComponent)this).Entity.GetComponent<BaseMontageComponent>();
		TimeScaleComponent = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		LoadDeathMontage();
		return true;
	}

	public bool IsDead()
	{
		return IsDeadInternal;
	}

	public bool IsDying()
	{
		return IsDyingInternal;
	}

	public bool IsLossDying()
	{
		return IsLossDyingInternal;
	}

	public bool IsDeadOrDying()
	{
		if (!IsDeadInternal)
		{
			return IsDyingInternal;
		}
		return true;
	}

	public virtual bool ExecuteDeath(long? contextId)
	{
		if (IsDeadInternal)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)20, "实体重复死亡", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Entity", ((object)((EntityComponent)this).Entity).ToString());
		buffer[1] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
		instance.Info((ELogModule)35, (ELogAuthor)20, "[DeathComponent]执行角色死亡逻辑", (ReadOnlySpan<(string, object)>)buffer);
		IsDeadInternal = true;
		IsDyingInternal = false;
		IsLossDyingInternal = false;
		TimeScaleComponent?.RemoveAllTimeScale();
		return true;
	}

	public virtual bool ExecuteDying(long? contextId)
	{
		if (IsDyingInternal)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)68, "实体重复濒死", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Entity", ((object)((EntityComponent)this).Entity).ToString());
		buffer[1] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
		instance.Info((ELogModule)35, (ELogAuthor)68, "[DeathComponent]执行角色濒死逻辑", (ReadOnlySpan<(string, object)>)buffer);
		IsDyingInternal = true;
		IsLossDyingInternal = false;
		TimeScaleComponent?.RemoveAllTimeScale();
		return true;
	}

	public virtual bool ExecuteLossDying(long? contextId)
	{
		if (IsLossDyingInternal)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)68, "实体重复失亡", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Entity", ((object)((EntityComponent)this).Entity).ToString());
		buffer[1] = ("PbDataId", ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
		instance.Info((ELogModule)35, (ELogAuthor)68, "[DeathComponent]执行角色失亡逻辑", (ReadOnlySpan<(string, object)>)buffer);
		IsLossDyingInternal = true;
		IsDyingInternal = false;
		return true;
	}

	protected bool HasDeathMontage(ECharacterDeathMontageType montageType)
	{
		if (!DeathMontageMap.ContainsKey(montageType))
		{
			return ReplaceDeathMontageMap.ContainsKey(montageType);
		}
		return true;
	}

	protected virtual UAnimMontage? GetDeathMontage(ECharacterDeathMontageType montageType)
	{
		return DeathMontageMap.GetValueOrDefault(montageType);
	}

	protected string? GetDeathMontageName(ECharacterDeathMontageType montageType)
	{
		return DeathMontagePathMap.GetValueOrDefault(montageType);
	}

	protected void PlayDeathMontageWithType(ECharacterDeathMontageType montageType, Action<bool>? endCallback = null, long? contextId = null, bool? forceDisableAnimOptimization = null)
	{
		int? num = null;
		if (ReplaceDeathMontageMap.TryGetValue(montageType, out OrderedDictionary<int, string> value) && value.Count > 0)
		{
			if (value.Count > 0)
			{
				string value2 = value.GetAt(value.Count - 1).Value;
				if (!string.IsNullOrEmpty(value2))
				{
					num = MontageComponent?.CreateTaskWithName(value2, null, endCallback);
				}
			}
		}
		else
		{
			UAnimMontage deathMontage = GetDeathMontage(montageType);
			if (deathMontage != null)
			{
				num = MontageComponent?.CreateTaskWithMontage(deathMontage, null, endCallback);
			}
		}
		if (!num.HasValue)
		{
			string item = DeathMontagePathMap[montageType];
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("montageType", montageType);
			buffer[1] = ("path", item);
			instance.Warn(CombatLog.EDebugModule.Animation, entity, "蒙太奇播放失败", buffer);
			endCallback?.Invoke(obj: true);
		}
		else
		{
			if (forceDisableAnimOptimization == true)
			{
				((EntityComponent)this).Entity.GetComponent<BaseAnimationComponent>()?.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.Death, enableAutoCancel: false);
			}
			MontageComponent?.PlayMontageTaskWhenReady(num.Value, 0f, contextId);
		}
	}

	protected bool TryPlayDeathMontageWithTag(Action<bool>? endCallback = null, long? contextId = null, bool? forceDisableAnimOptimization = null)
	{
		int? num = null;
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component != null && TagDeathMontageConfigMap.Count > 0)
		{
			foreach (var value in TagDeathMontageConfigMap.Values)
			{
				if (component.HasTag(value.TagId))
				{
					num = MontageComponent?.CreateTaskWithName(value.MontageName, null, endCallback);
					break;
				}
			}
		}
		if (num.HasValue)
		{
			if (forceDisableAnimOptimization == true)
			{
				((EntityComponent)this).Entity.GetComponent<BaseAnimationComponent>()?.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.Death, enableAutoCancel: false);
			}
			MontageComponent?.PlayMontageTaskWhenReady(num.Value, 0f, contextId);
			return true;
		}
		return false;
	}

	public int ReplaceDeathMontage(ECharacterDeathMontageType montageType, string montageName)
	{
		if (!ReplaceDeathMontageMap.TryGetValue(montageType, out OrderedDictionary<int, string> value))
		{
			value = (ReplaceDeathMontageMap[montageType] = new OrderedDictionary<int, string>());
		}
		value.TryAdd(++ReplaceHandleId, montageName);
		return ReplaceHandleId;
	}

	public void ResetDeathMontage(int handle)
	{
		foreach (OrderedDictionary<int, string> value in ReplaceDeathMontageMap.Values)
		{
			value.Remove(handle);
		}
	}

	public int RegisterTagDeathMontage(int tagId, string tagName, string montageName)
	{
		int num = ++TagReplaceHandleId;
		TagDeathMontageConfigMap[num] = (tagId, tagName, montageName);
		return num;
	}

	public void UnregisterTagDeathMontage(int tagId, string montageName)
	{
		int? num = null;
		foreach (KeyValuePair<int, (int, string, string)> item in TagDeathMontageConfigMap)
		{
			(int, string, string) value = item.Value;
			if (value.Item1 == tagId && value.Item3 == montageName)
			{
				num = item.Key;
				break;
			}
		}
		if (num.HasValue)
		{
			TagDeathMontageConfigMap.Remove(num.Value);
		}
		if (TagDeathMontageConfigMap.Count <= 0)
		{
			return;
		}
		CombatLog.Instance.Error(CombatLog.EDebugModule.StateMachineNew, ((EntityComponent)this).Entity, "[DeathComponent]标签蒙太奇配置Map未正确清空,可能同时激活了多个状态机BindState:替换死亡动画_Tag", ("剩余数量", (object)TagDeathMontageConfigMap.Count));
		int num2 = 0;
		foreach (var value2 in TagDeathMontageConfigMap.Values)
		{
			num2++;
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			string message = $"[剩余配置{num2}]";
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("TagId", value2.TagId);
			buffer[1] = ("TagName", value2.TagName);
			buffer[2] = ("MontageName", value2.MontageName);
			instance.Error(CombatLog.EDebugModule.StateMachineNew, entity, message, buffer);
		}
		TagDeathMontageConfigMap.Clear();
	}

	private void LoadDeathMontage()
	{
		foreach (var (key, name) in DeathMontagePathMap)
		{
			UAnimMontage val = MontageComponent?.GetMontageByName(name);
			if (val != null)
			{
				DeathMontageMap[key] = val;
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseDeathComponent baseDeathComponent = (BaseDeathComponent)(object)componentTemplate;
		IsDeadInternal = baseDeathComponent.IsDeadInternal;
		IsDyingInternal = baseDeathComponent.IsDyingInternal;
		IsLossDyingInternal = baseDeathComponent.IsLossDyingInternal;
		if (baseDeathComponent.MontageComponent == null)
		{
			MontageComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MontageComponent), "MontageComponent"))
		{
			return false;
		}
		if (baseDeathComponent.TimeScaleComponent == null)
		{
			TimeScaleComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComponent), "TimeScaleComponent"))
		{
			return false;
		}
		if (baseDeathComponent.DeathMontageMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DeathMontageMap), "DeathMontageMap"))
		{
			return false;
		}
		ReplaceHandleId = baseDeathComponent.ReplaceHandleId;
		if (baseDeathComponent.ReplaceDeathMontageMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ReplaceDeathMontageMap), "ReplaceDeathMontageMap"))
		{
			return false;
		}
		if (baseDeathComponent.TagDeathMontageConfigMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagDeathMontageConfigMap), "TagDeathMontageConfigMap"))
		{
			return false;
		}
		TagReplaceHandleId = baseDeathComponent.TagReplaceHandleId;
		return true;
	}
}
