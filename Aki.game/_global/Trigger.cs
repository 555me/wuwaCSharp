using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using CSharpScript.Utils;

public abstract class Trigger
{
	private readonly Formula Formula;

	protected ETriggerEvent TriggerType;

	private bool IsActive;

	protected EExecuteType ExecuteType;

	private bool LastFormulaResult;

	private double accumulateValue;

	private long instigatorId;

	private readonly bool formulaUsesInstigator;

	public int IterationLock = -1;

	protected string? DebugName;

	public ITriggerConfig? Config { get; set; }

	public int Handle { get; set; }

	public CharacterTriggerComponent? OwnerTriggerComp { get; set; }

	public TTriggerCallback? Callback { get; set; }

	public TTriggerChecker? Checker { get; set; }

	public Trigger(ITriggerConfig? config, int handle, CharacterTriggerComponent? ownerTriggerComp, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> functions, TTriggerCallback? callback, TTriggerChecker? checker)
	{
		if (config == null)
		{
			throw new Exception("找不到对应的Trigger配置");
		}
		Config = config;
		Handle = handle;
		OwnerTriggerComp = ownerTriggerComp;
		Callback = callback;
		Checker = checker;
		if (!Enum.TryParse<ETriggerEvent>((config.Type == "temp_hittrigger1.0") ? "temp_hittrigger1_0" : config.Type, out var result))
		{
			throw new Exception("找不到对应的Trigger触发器类型");
		}
		TriggerType = result;
		ExecuteType = config.ExecuteType;
		LastFormulaResult = false;
		string formula = config.Formula;
		formulaUsesInstigator = formula?.Contains("Instigator") ?? false;
		Dictionary<string, Func<TFormulaValue[], TFormulaValue>> builtinFunctions = new Dictionary<string, Func<TFormulaValue[], TFormulaValue>>(functions);
		Formula = new Formula(formula).SetBuiltinFunctions(builtinFunctions).AddBuiltinFunction("Accumulate", (TFormulaValue[] args) =>
		{
			float num = (float)args[0];
			float num2 = (float)args[1];
			if (args.Length >= 3 && !(bool)args[2])
			{
				return TFormulaValue.FromBool(value: false);
			}
			accumulateValue += num;
			if (accumulateValue >= (double)num2)
			{
				accumulateValue = 0.0;
				return TFormulaValue.FromBool(value: true);
			}
			return TFormulaValue.FromBool(value: false);
		}).SetDefaultParams(config.Params)
			.SetDefaultParam("Owner", TFormulaValue.FromEntity((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null));
	}

	private static TFormulaValue FromJsonElement(JsonElement json)
	{
		switch (json.ValueKind)
		{
		case JsonValueKind.String:
			return TFormulaValue.FromString(json.GetString() ?? string.Empty);
		case JsonValueKind.True:
		case JsonValueKind.False:
			return TFormulaValue.FromBool(json.GetBoolean());
		case JsonValueKind.Number:
		{
			if (json.TryGetInt32(out var value))
			{
				return TFormulaValue.FromInt(value);
			}
			if (json.TryGetInt64(out var value2))
			{
				return TFormulaValue.FromLong(value2);
			}
			if (json.TryGetSingle(out var value3))
			{
				return TFormulaValue.FromFloat(value3);
			}
			break;
		}
		}
		return default;
	}

	public bool CanContinuousTrigger()
	{
		return ExecuteType != EExecuteType.DisableContinuousTrigger;
	}

	public void SetInstigatorId(long id)
	{
		instigatorId = id;
	}

	private Entity? ResolveInstigator()
	{
		if (instigatorId <= 0)
		{
			return null;
		}
		WorldEntity worldEntity = CreatureModel.Instance.GetEntity(instigatorId)?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return null;
		}
		return (Entity?)(object)worldEntity;
	}

	public void EvaluateAndExecute(Dictionary<string, TFormulaValue>? extraParams = null)
	{
		Entity val = ResolveInstigator();
		if (formulaUsesInstigator && instigatorId > 0 && val == null)
		{
			CombatLog instance = CombatLog.Instance;
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			Entity entity = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("触发器", GetDebugName());
			buffer[1] = ("instigatorId", instigatorId);
			instance.Warn(CombatLog.EDebugModule.PassiveSkill, entity, "触发器条件公式使用了施加者(Instigator)，但施加者无效或为空：Instigator将按null参与求值，条件极可能不成立", buffer);
		}
		Formula.SetDefaultParam("Instigator", (val != null) ? TFormulaValue.FromEntity(val) : default(TFormulaValue));
		if (Formula.Evaluate(extraParams).TryGetBool(out var value) & value)
		{
			if (!CanContinuousTrigger() && LastFormulaResult)
			{
				return;
			}
			LastFormulaResult = true;
			try
			{
				if (TryLock())
				{
					Callback?.Invoke(Formula.Params, extraParams);
					Unlock();
					return;
				}
				CombatLog instance2 = CombatLog.Instance;
				CharacterTriggerComponent? ownerTriggerComp2 = OwnerTriggerComp;
				Entity entity2 = ((ownerTriggerComp2 != null) ? ((EntityComponent)ownerTriggerComp2).Entity : null);
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("触发器", GetDebugName());
				buffer2[1] = ("Formula", Formula.GetTotalFormulaString());
				instance2.Error(CombatLog.EDebugModule.PassiveSkill, entity2, "被动技能不能在同一个调用栈中递归触发", buffer2);
				return;
			}
			catch (Exception ex)
			{
				Unlock();
				CombatLog instance3 = CombatLog.Instance;
				CharacterTriggerComponent? ownerTriggerComp3 = OwnerTriggerComp;
				Entity entity3 = ((ownerTriggerComp3 != null) ? ((EntityComponent)ownerTriggerComp3).Entity : null);
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("触发器", GetDebugName());
				buffer3[1] = ("Formula", Formula.GetTotalFormulaString());
				buffer3[2] = ("错误信息", ex.Message);
				instance3.ErrorWithStack(CombatLog.EDebugModule.PassiveSkill, entity3, "触发器回调函数执行错误", ex, buffer3);
				return;
			}
		}
		LastFormulaResult = false;
	}

	protected bool TryLock()
	{
		if (IterationLock == Time.Instance.Frame)
		{
			return false;
		}
		IterationLock = Time.Instance.Frame;
		return true;
	}

	protected void Unlock()
	{
		IterationLock = -1;
	}

	public virtual void OnInitParams(string[] triggerParams)
	{
	}

	public void SetActive(bool isActive)
	{
		if (IsActive != isActive)
		{
			IsActive = isActive;
			if (isActive)
			{
				OnActive();
			}
			else
			{
				OnInactive();
			}
		}
	}

	protected abstract void OnActive();

	protected abstract void OnInactive();

	public virtual void Destroy()
	{
		SetActive(isActive: false);
		Formula?.Dispose();
		OwnerTriggerComp = null;
		Config = null;
		ExecuteType = EExecuteType.Default;
		LastFormulaResult = false;
		Callback = null;
	}

	public string GetLastFormulaResult()
	{
		return string.Empty;
	}

	[Conditional("DEBUG")]
	public void SetDebugName(string name)
	{
	}

	public virtual string GetDebugName()
	{
		return string.Empty;
	}

	public virtual string GetDebugTriggerType()
	{
		return string.Empty;
	}

	protected static string GetDamageCalculationTypeText(ECalculationType calculationType)
	{
		return calculationType switch
		{
			ECalculationType.Heal => "治疗", 
			ECalculationType.Cost => "Cost", 
			ECalculationType.Hurt => "伤害", 
			_ => calculationType.ToString(), 
		};
	}

	public string? GetDebugFormulaString()
	{
		return null;
	}

	public static Trigger? Create(ETriggerEvent triggerType, ITriggerConfig? config, int handle, CharacterTriggerComponent? ownerTriggerComp, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> functions, TTriggerCallback? callback, TTriggerChecker? checker)
	{
		return triggerType switch
		{
			ETriggerEvent.HitTrigger => (Trigger?)new HitTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.temp_hittrigger1_0 => new HitTriggerIncludingVision(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.BeHitTrigger => new BeHitTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.AttributeChangedTrigger => new AttributeChangedTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.TeamAttributeChangeTrigger => new TeamAttributeChangedTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.TagTrigger => new TagTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.TagStackTrigger => new TagStackTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.LimitDodgeTrigger => new LimitDodgeTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.SkillTrigger => new SkillTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.DamageTrigger => new DamageTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.BeDamageTrigger => new BeDamageTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.GlobalDamageTrigger => new GlobalDamageTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.DeathTrigger => new DeathTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.KillTrigger => new KillTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.GameplayEventTrigger => new GameplayEventTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.QteGoBattleTrigger => new QteGoBattleTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.QteGoDownTrigger => new QteGoDownTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.BuffInstigatorTrigger => new BuffInstigatorTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.BuffVictimTrigger => new BuffVictimTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.BuffStackInstigatorTrigger => new BuffStackInstigatorTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.VisionTrigger => new VisionTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.DamageIdTrigger => new DamageIdTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.BuffAddFailureTrigger => new BuffAddFailureTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.ShieldTrigger => new ShieldTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.ShowTargetTrigger => new ShowTargetTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.ClearShowTargetTrigger => new ClearShowTargetTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.RegionDetectTrigger => new RegionDetectTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.BreakWeaknessTrigger => new BreakWeaknessTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.EnterBattleTrigger => new EnterBattleTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.LeaveBattleTrigger => new LeaveBattleTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.SquadAttributeChangeTrigger => new SquadAttributeChangeTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.BuffStackMaxTrigger => new BuffStackMaxTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			ETriggerEvent.CustomBattleEventTrigger => new CustomBattleEventTrigger(config, handle, ownerTriggerComp, functions, callback, checker), 
			_ => null, 
		};
	}
}
