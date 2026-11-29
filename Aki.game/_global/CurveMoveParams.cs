using AkiClient.Game.Aki.Character.BaseCharacter;

internal class CurveMoveParams
{
	public CharacterActorComponent? CharActorComp;

	public CharacterUnifiedStateComponent? CharUnifiedComp;

	public CharacterSkillComponent? CharSkillComp;

	public BaseActorComponent? TargetActorComp;

	public CharacterActorComponent? TargetCharActorComp;

	public double NowTime;

	public double TotalTime;

	public string SocketName = "";

	public readonly Vector LastLocation = Vector.Create();

	public readonly Vector InitLocation = Vector.Create();

	public readonly Vector TargetOffset = Vector.Create();

	public readonly Vector TargetPos = Vector.Create();

	public readonly Vector LastTargetPos = Vector.Create();

	public readonly Vector TargetVec = Vector.Create();

	public bool AlongStraightLine;

	public bool AllowMovement;

	public bool CanSetActorTargetPos;

	public bool FlyingMove;

	public float LastSplineDistance;

	public bool RefreshTarget(string key, string socket, EPositionDatumTarget datum, ECurveMoveTargetBlackboardType? keyType = null)
	{
		BaseActorComponent? targetActorComp = TargetActorComp;
		if (targetActorComp != null)
		{
			Entity entity = ((EntityComponent)targetActorComp).Entity;
			if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
			{
				goto IL_0046;
			}
		}
		TargetActorComp = null;
		TargetCharActorComp = null;
		goto IL_0046;
		IL_0046:
		LastLocation.DeepCopy(CharActorComp.LastActorLocation);
		if (keyType == ECurveMoveTargetBlackboardType.LocationVector)
		{
			TargetActorComp = CharActorComp;
			TargetCharActorComp = CharActorComp;
			SocketName = socket;
			return true;
		}
		switch (datum)
		{
		case EPositionDatumTarget.User:
			TargetActorComp = CharActorComp;
			TargetCharActorComp = CharActorComp;
			SocketName = socket;
			break;
		case EPositionDatumTarget.Skill:
		{
			EntityHandle entityHandle = CharSkillComp?.GetSkillTargetForAns();
			if (entityHandle == null || !entityHandle.Valid)
			{
				return false;
			}
			BaseActorComponent? targetActorComp3 = TargetActorComp;
			if (targetActorComp3 != null)
			{
				Entity entity3 = ((EntityComponent)targetActorComp3).Entity;
				if (((entity3 != null) ? new bool?(((ObjectBase)entity3).Valid) : ((bool?)null)) == true && entityHandle.Id == ((ObjectBase)((EntityComponent)TargetActorComp).Entity).Id)
				{
					return true;
				}
			}
			TargetActorComp = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
			TargetCharActorComp = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>();
			SocketName = CharSkillComp.SkillTargetSocket;
			break;
		}
		case EPositionDatumTarget.Blackboard:
		{
			Entity targetEntity = GetTargetEntity(key, keyType);
			if (targetEntity == null || !((ObjectBase)targetEntity).Valid)
			{
				return false;
			}
			BaseActorComponent? targetActorComp2 = TargetActorComp;
			if (targetActorComp2 != null)
			{
				Entity entity2 = ((EntityComponent)targetActorComp2).Entity;
				if (((entity2 != null) ? new bool?(((ObjectBase)entity2).Valid) : ((bool?)null)) == true && ((ObjectBase)((EntityComponent)TargetActorComp).Entity).Id == ((ObjectBase)targetEntity).Id)
				{
					return true;
				}
			}
			TargetActorComp = targetEntity.GetComponent<BaseActorComponent>();
			TargetCharActorComp = targetEntity.GetComponent<CharacterActorComponent>();
			SocketName = socket;
			break;
		}
		}
		return true;
	}

	private Entity? GetTargetEntity(string key, ECurveMoveTargetBlackboardType? keyType)
	{
		int? num = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)((EntityComponent)CharActorComp).Entity).Id, key);
		if (keyType == ECurveMoveTargetBlackboardType.CreatureDataId)
		{
			if (num.HasValue && num != 0)
			{
				return (Entity?)(object)CreatureModel.Instance.GetEntity(num.Value)?.Entity;
			}
			return null;
		}
		if (!num.HasValue || num == 0)
		{
			num = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)CharActorComp).Entity).Id, key);
			if (!num.HasValue || num == 0)
			{
				return null;
			}
		}
		return EntitySystem.Instance.Get(num.Value);
	}

	public void Clear()
	{
		CharActorComp = null;
		CharUnifiedComp = null;
		CharSkillComp = null;
		TargetActorComp = null;
		TargetCharActorComp = null;
		SocketName = "";
	}
}
