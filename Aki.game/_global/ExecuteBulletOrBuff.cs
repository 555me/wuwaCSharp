using System;

public class ExecuteBulletOrBuff(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	public EPassiveEffectGoalType GoalType;

	public long[] Ids = Array.Empty<long>();

	public double[]? Times;

	public bool UseCustomTimes;

	private CustomTimesConfig?[]? CustomTimesConfigs;

	public EPassiveEffectTargetType BulletPosType;

	private const int DEFAULT_PASSIVE_BUFF_REMOVE_TIMES = -1;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length >= 2)
		{
			TargetType = EExecutionTargetType.Self;
			GoalType = (EPassiveEffectGoalType)int.Parse(extraEffectParameters_[0]);
			Ids = Array.ConvertAll(extraEffectParameters_[1].Split('#'), long.Parse);
			Times = ((extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2])) ? Array.ConvertAll(extraEffectParameters_[2].Split('#'), double.Parse) : Array.Empty<double>());
			UseCustomTimes = extraEffectParameters_.Length > 3 && !string.IsNullOrEmpty(extraEffectParameters_[3]) && int.Parse(extraEffectParameters_[3]) == 1;
			BulletPosType = (EPassiveEffectTargetType)int.Parse((extraEffectParameters_.Length > 4 && !string.IsNullOrEmpty(extraEffectParameters_[4])) ? extraEffectParameters_[4] : 0.ToString());
			if (UseCustomTimes)
			{
				CustomTimesConfigs = CustomTimesConfigParser.ParseConfigs(parameters.ExtraEffectGrowParameters3, BuffId);
			}
		}
	}

	public override object? OnExecute(params object[] args)
	{
		switch (GoalType)
		{
		case EPassiveEffectGoalType.Buff:
			ExecutePerId(ProcessBuffId);
			break;
		case EPassiveEffectGoalType.Bullet:
			ExecutePerId(ProcessBulletId);
			break;
		case EPassiveEffectGoalType.RemoveBuff:
			ExecutePerId(ProcessBuffRemoveId);
			break;
		}
		return null;
	}

	protected IBuffComponent? GetBulletTarget()
	{
		return BulletPosType switch
		{
			EPassiveEffectTargetType.ForSelf => OwnerBuffComponent, 
			EPassiveEffectTargetType.ForTarget => OpponentBuffComponent, 
			EPassiveEffectTargetType.ForBuffInstigator => InstigatorBuffComponent, 
			EPassiveEffectTargetType.ForBuffHolderTarget => GetBuffHolderSkillTarget(), 
			_ => null, 
		};
	}

	protected IBuffComponent? GetBuffHolderSkillTarget()
	{
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		object obj;
		if (ownerBuffComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity? entity = ownerBuffComponent.GetEntity();
			obj = ((entity == null) ? null : entity.CheckGetComponent<CharacterSkillComponent>()?.SkillTarget);
		}
		EntityHandle entityHandle = (EntityHandle)obj;
		if (entityHandle == null)
		{
			return OwnerBuffComponent;
		}
		WorldEntity? entity2 = entityHandle.Entity;
		if (entity2 == null)
		{
			return null;
		}
		return ((Entity)entity2).CheckGetComponent<BaseBuffComponent>();
	}

	protected void ExecutePerId(Action<long, float, IBuffComponent> execFunction)
	{
		for (int i = 0; i < Ids.Length; i++)
		{
			IBuffComponent buffComponent = GetEffectTarget();
			if (buffComponent is PlayerBuffComponent playerBuffComponent)
			{
				buffComponent = playerBuffComponent.GetCurrentBuffComponent();
			}
			if (buffComponent != null)
			{
				float times = GetTimes(i);
				if (!UseCustomTimes || times != 0f)
				{
					execFunction(Ids[i], times, buffComponent);
				}
			}
		}
	}

	protected void ProcessBulletId(long id, float times, IBuffComponent target)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Nullable initialTransform = GetBulletTarget()?.GetActorComponent()?.ActorTransform;
		EntityHandle? instigatorEntity = InstigatorEntity;
		object obj;
		if (instigatorEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = instigatorEntity.Entity;
			obj = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Actor);
		}
		TsBaseCharacter tsBaseCharacter = (TsBaseCharacter)obj;
		if (tsBaseCharacter == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("持有者", OwnerBuffComponent?.GetDebugName());
			instance.Warn((ELogModule)35, (ELogAuthor)20, "尝试执行添加子弹的额外效果时找不到对应的buff施加者", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (initialTransform.HasValue)
		{
			long? messageId = Buff.MessageId;
			for (int i = 0; (float)i < times; i++)
			{
				BulletController.Instance.CreateBulletCustomTarget(tsBaseCharacter, id.ToString(), initialTransform, new BulletController.BulletCreateParams
				{
					SyncType = EBulletSyncType.SyncCreate,
					CreateOnAuthority = false
				}, messageId);
			}
		}
	}

	private void ProcessBuffId(long id, float stackNum, IBuffComponent target)
	{
		target.AddIterativeBuff(id, Buff, (int)stackNum, isIterable: true, $"瞬间型额外效果迭代添加（前置buff Id={BuffId}）");
	}

	private void ProcessBuffRemoveId(long id, float stackNum, IBuffComponent target)
	{
		target.RemoveBuff(id, (int)stackNum, $"瞬间型额外效果移除（前置buff Id={BuffId}）", null, null, Buff?.InstigatorId);
	}

	private float GetTimes(int index)
	{
		if (UseCustomTimes)
		{
			float? customTimes = GetCustomTimes();
			if (customTimes.HasValue)
			{
				return customTimes.Value;
			}
		}
		return GoalType switch
		{
			EPassiveEffectGoalType.Buff => (float)AbilityUtils.GetArrayValue(Times, index, 0.0), 
			EPassiveEffectGoalType.Bullet => (float)AbilityUtils.GetArrayValue(Times, index, 1.0), 
			EPassiveEffectGoalType.RemoveBuff => (float)AbilityUtils.GetArrayValue(Times, index, -1.0), 
			_ => 0f, 
		};
	}

	private float? GetCustomTimes()
	{
		CustomTimesConfig customTimesConfig = Array.Find(CustomTimesConfigs ?? Array.Empty<CustomTimesConfig>(), (CustomTimesConfig v) => v != null && v.CalcType == ECustomTimesCalcType.DependAttribute);
		if (customTimesConfig == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)103, "自定义Times已开启(UseCustomTimes)，但未找到有效的依赖属性(DependAttribute)配置，将回退到默认Times", new ReadOnlySpan<(string, object)>(("buffId", (object)BuffId)));
			return null;
		}
		BaseAttributeComponent customTimesAttributeComponent = GetCustomTimesAttributeComponent(customTimesConfig.ValueTarget);
		if (customTimesAttributeComponent == null)
		{
			return null;
		}
		return CustomTimesConfigParser.CalcCustomTimes(customTimesConfig, customTimesAttributeComponent);
	}

	private BaseAttributeComponent? GetCustomTimesAttributeComponent(ECustomTimesValueTarget valueTarget)
	{
		return valueTarget switch
		{
			ECustomTimesValueTarget.Owner => OwnerBuffComponent?.GetAttributeComponent(), 
			ECustomTimesValueTarget.Instigator => InstigatorBuffComponent?.GetAttributeComponent(), 
			_ => null, 
		};
	}
}
