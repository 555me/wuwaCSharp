using Aki.Protocol.Summon;

public class PhantomAssistExecution(RequireAndLimits requireAndLimits) : InitExecution(requireAndLimits)
{
	private ESummonType SummonType;

	private int FollowIndex;

	private int SkillId;

	private ESkillTargetType SkillTargetType = ESkillTargetType.Owner;

	protected override bool CheckExecutable()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		SummonType = (ESummonType)((extraEffectParameters_ != null && extraEffectParameters_.Length != 0) ? int.Parse(extraEffectParameters_[0]) : 0);
		FollowIndex = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 1) ? int.Parse(extraEffectParameters_[1]) : 0);
		SkillId = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 2) ? int.Parse(extraEffectParameters_[2]) : 0);
		SkillTargetType = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 3) ? ((ESkillTargetType)int.Parse(extraEffectParameters_[3])) : ESkillTargetType.Owner);
	}

	public override object? OnExecute(params object[] args)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Entity val = OwnerBuffComponent?.GetEntity();
		EntityHandle entityHandle = ((val != null) ? PhantomUtil.GetSummonedEntity(val, SummonType, FollowIndex) : null);
		if (entityHandle?.Entity == null)
		{
			return null;
		}
		CharacterSkillComponent component = ((Entity)entityHandle.Entity).GetComponent<CharacterSkillComponent>();
		if (component == null)
		{
			return null;
		}
		component.BeginSkillAsync(SkillId, new SkillParam
		{
			Target = (Entity?)(object)GetSkillTarget()?.Entity,
			Reason = "PhantomAssistExecution.OnExecute"
		});
		return null;
	}

	private EntityHandle? GetSkillTarget()
	{
		EntityHandle result = null;
		switch (SkillTargetType)
		{
		case ESkillTargetType.SkillTarget:
			result = OwnerBuffComponent?.GetSkillComponent()?.SkillTarget;
			break;
		case ESkillTargetType.LockOnTarget:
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
				obj = ((entity == null) ? null : entity.GetComponent<CharacterLockOnComponent>()?.GetCurrentTarget());
			}
			result = (EntityHandle)obj;
			break;
		}
		case ESkillTargetType.Owner:
			result = CharacterModel.Instance.GetHandleByEntity(OwnerBuffComponent?.GetEntity());
			break;
		}
		return result;
	}
}
