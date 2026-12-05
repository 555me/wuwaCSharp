using System;

public class AddBulletTrigger(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : PassiveEffects(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private long[] BulletIds = Array.Empty<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		EventType = (EBuffTriggerType)int.Parse(extraEffectParameters_[0]);
		TargetType = (EPassiveEffectTargetType)int.Parse(extraEffectParameters_[1]);
		string[] array = extraEffectParameters_[2].Split('#');
		BulletIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BulletIds[i] = long.Parse(array[i]);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Entity val = GetEffectTarget()?.GetEntity();
		Nullable initialTransform = ((val == null) ? ((Nullable)null) : val.CheckGetComponent<BaseActorComponent>()?.ActorTransform);
		BaseBuffComponent? instigatorBuffComponent = InstigatorBuffComponent;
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
		Entity val2 = (Entity)obj;
		IActiveBuff buff = Buff;
		if (val == null || val2 == null || !initialTransform.HasValue || buff == null)
		{
			if (buff == null && ActiveHandleId >= 0)
			{
				CombatLog instance = CombatLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("handleId", ActiveHandleId);
				buffer[1] = ("eventType", EventType);
				instance.Warn(CombatLog.EDebugModule.Buff, val, "AddBulletTrigger 执行时所属buff已不存在，跳过创建子弹", buffer);
			}
			return null;
		}
		long? messageId = buff.MessageId;
		for (int i = 0; i < BulletIds.Length; i++)
		{
			BulletController.Instance.CreateBulletCustomTarget(val2, BulletIds[i].ToString(), initialTransform, new BulletController.BulletCreateParams
			{
				SyncType = EBulletSyncType.SyncCreate,
				CreateOnAuthority = false
			}, messageId);
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		return string.Empty;
	}
}
