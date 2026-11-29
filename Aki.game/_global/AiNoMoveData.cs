internal sealed class AiNoMoveData
{
	public int EntityId;

	private Vector LastLocation = Vector.Create();

	private Rotator LastRotation = Rotator.Create();

	private double LastMoveTime;

	private EAiNoMoveResetCondition ResetConditionMask;

	public AiNoMoveData(int entityId)
	{
		EntityId = entityId;
		LastMoveTime = (GameModeModel.Instance.IsMulti ? TimeUtil.Instance.GetServerTimeStamp() : Time.Instance.WorldTime);
	}

	public bool Tick()
	{
		Entity val = EntitySystem.Instance.Get(EntityId);
		BaseActorComponent baseActorComponent = ((val != null) ? val.GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid)
		{
			return false;
		}
		if (ShouldResetNoMoveTime(val) || !baseActorComponent.ActorLocationProxy.Equals(LastLocation, 9.999999747378752E-05) || !baseActorComponent.ActorRotationProxy.Equals(LastRotation, 0.0001f))
		{
			LastMoveTime = GetWorldTime();
		}
		LastLocation.DeepCopy(baseActorComponent.ActorLocationProxy);
		LastRotation.DeepCopy(baseActorComponent.ActorRotationProxy);
		return true;
	}

	public void UpdateResetConditionMask(EAiNoMoveResetCondition resetConditionMask)
	{
		ResetConditionMask = resetConditionMask;
		if (resetConditionMask != EAiNoMoveResetCondition.None)
		{
			Entity val = EntitySystem.Instance.Get(EntityId);
			if (val != null && ShouldResetNoMoveTime(val))
			{
				ResetTime();
			}
		}
	}

	private bool ShouldResetNoMoveTime(Entity entity)
	{
		if ((ResetConditionMask & EAiNoMoveResetCondition.SitOnChairTask) != 0)
		{
			NpcSitOnChairComponent component = entity.GetComponent<NpcSitOnChairComponent>();
			if (component != null && component.IsSitOnChairTaskRunning)
			{
				return true;
			}
		}
		return false;
	}

	public void ResetTime()
	{
		LastMoveTime = GetWorldTime();
	}

	private double GetWorldTime()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			return Time.Instance.WorldTime;
		}
		return TimeUtil.Instance.GetServerTimeStamp();
	}

	public double GetNoMoveTime()
	{
		return GetWorldTime() - LastMoveTime;
	}
}
