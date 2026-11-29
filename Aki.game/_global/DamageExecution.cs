using System;

public class DamageExecution : PeriodExecution
{
	public long[][]? DamageIdList;

	public DamageExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			DamageIdList = Array.Empty<long[]>();
			return;
		}
		DamageIdList = new long[extraEffectParameters_.Length][];
		for (int i = 0; i < extraEffectParameters_.Length; i++)
		{
			string[] array = extraEffectParameters_[i].Split('|');
			long[] array2 = new long[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				string[] array3 = array[j].Split('#');
				array2[j] = long.Parse(array3[0]);
			}
			DamageIdList[i] = array2;
		}
	}

	public override object? OnExecute(params object[] args)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		int stackCount = Buff.StackCount;
		long[] levelValue = AbilityUtils.GetLevelValue(DamageIdList, stackCount, Array.Empty<long>());
		if (OwnerBuffComponent == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity? ownerEntity = OwnerEntity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("handle", Buff?.Handle);
			buffer[1] = ("buffId", BuffId);
			instance.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "触发结算异常,OwnerBuffComponent为空", buffer);
			return null;
		}
		Entity? entity = OwnerBuffComponent.GetEntity();
		BaseDamageComponent baseDamageComponent = ((entity != null) ? entity.CheckGetComponent<BaseDamageComponent>() : null);
		Nullable val = OwnerBuffComponent.GetActorComponent()?.ActorLocation;
		EntityHandle? instigatorEntity = InstigatorEntity;
		Entity val2 = (Entity)(object)((instigatorEntity != null && instigatorEntity.Valid) ? InstigatorEntity.Entity : ((WorldEntity?)(object)OwnerEntity));
		if (baseDamageComponent == null || !val.HasValue || val2 == null || !val2.IsInit)
		{
			CombatLog instance2 = CombatLog.Instance;
			Entity? ownerEntity2 = OwnerEntity;
			_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
			buffer2[0] = ("handle", Buff?.Handle);
			buffer2[1] = ("buffId", BuffId);
			buffer2[2] = ("damageComponent", baseDamageComponent == null);
			buffer2[3] = ("hitPosition", !val.HasValue);
			buffer2[4] = ("attacker", val2 == null);
			buffer2[5] = ("IsInit", (val2 != null) ? new bool?(val2.IsInit) : ((bool?)null));
			instance2.Warn(CombatLog.EDebugModule.Buff, ownerEntity2, "结算触发异常", buffer2);
			return null;
		}
		long[] array = levelValue;
		foreach (long damageDataId in array)
		{
			baseDamageComponent.ExecuteBuffDamage(new BuffDamageParam
			{
				DamageDataId = damageDataId,
				SkillLevel = Level,
				Attacker = val2,
				HitPosition = val.Value,
				BuffId = BuffId
			}, new Partial_RequirementPayload(), Buff.MessageId.Value);
		}
		return null;
	}
}
