using System;

public class ExecuteAddBulletByStackCount : PeriodExecution
{
	public string[][]? Ids;

	public EPassiveEffectTargetType BulletPosType;

	public ExecuteAddBulletByStackCount(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		TargetType = EExecutionTargetType.Self;
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0)
		{
			Ids = Array.Empty<string[]>();
			BulletPosType = EPassiveEffectTargetType.ForSelf;
			return;
		}
		BulletPosType = (EPassiveEffectTargetType)int.Parse(extraEffectParameters_[0]);
		Ids = new string[Math.Max(0, extraEffectParameters_.Length - 1)][];
		for (int i = 1; i < extraEffectParameters_.Length; i++)
		{
			Ids[i - 1] = Array.ConvertAll(extraEffectParameters_[i].Split('#'), (string v) => v.Trim());
		}
	}

	public override object? OnExecute(params object[] args)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		int stackCount = Buff.StackCount;
		string[] levelValue = AbilityUtils.GetLevelValue(Ids, stackCount, Array.Empty<string>());
		Nullable initialTransform = GetBulletTarget()?.GetActorComponent()?.ActorTransform;
		CharacterBuffComponent? instigatorBuffComponent = InstigatorBuffComponent;
		object obj;
		if (instigatorBuffComponent == null)
		{
			obj = null;
		}
		else
		{
			BaseActorComponent? actorComponent = instigatorBuffComponent.GetActorComponent();
			obj = ((actorComponent != null) ? ((EntityComponent)actorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		if (val == null || !initialTransform.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("持有者", Buff?.GetOwnerDebugName());
			buffer[2] = ("施加者", Buff.InstigatorId);
			instance.Warn((ELogModule)35, (ELogAuthor)20, "尝试执行添加子弹的额外效果时找不到对应的buff施加者或接收者", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		long? messageId = Buff.MessageId;
		string[] array = levelValue;
		foreach (string bulletRowName in array)
		{
			BulletController.Instance.CreateBulletCustomTarget(val, bulletRowName, initialTransform, new BulletController.BulletCreateParams
			{
				SyncType = EBulletSyncType.SyncCreate,
				CreateOnAuthority = false
			}, messageId);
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
}
