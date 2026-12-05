using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

internal class PositionBranchTargetParams
{
	public BaseActorComponent? BaseActorComp;

	public BaseUnifiedStateComponent? BaseUnifiedComp;

	public BaseSkillComponent? BaseSkillComp;

	public BaseActorComponent? TargetBaseActorComp;

	public CharacterActorComponent? TargetCharActorComp;

	public Vector? TargetPos;

	public float NowTime;

	public float TotalTime;

	public string SocketName = "";

	public readonly Vector LastLocation = Vector.Create();

	public bool RefreshTarget(string blackboardKey, EAnsBranchTargetBlackboardType blackBoardType, string blackBoardSocket)
	{
		BaseActorComponent? targetBaseActorComp = TargetBaseActorComp;
		if (targetBaseActorComp != null)
		{
			Entity entity = ((EntityComponent)targetBaseActorComp).Entity;
			if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
			{
				goto IL_0046;
			}
		}
		TargetBaseActorComp = null;
		TargetCharActorComp = null;
		goto IL_0046;
		IL_0046:
		if (string.IsNullOrEmpty(blackboardKey))
		{
			EntityHandle entityHandle = BaseSkillComp?.GetSkillTargetForAns();
			if (entityHandle == null || !entityHandle.Valid)
			{
				return false;
			}
			BaseActorComponent? targetBaseActorComp2 = TargetBaseActorComp;
			if (targetBaseActorComp2 != null)
			{
				Entity entity2 = ((EntityComponent)targetBaseActorComp2).Entity;
				if (((entity2 != null) ? new bool?(((ObjectBase)entity2).Valid) : ((bool?)null)) == true && entityHandle.Id == ((ObjectBase)((EntityComponent)TargetBaseActorComp).Entity).Id)
				{
					return true;
				}
			}
			TargetBaseActorComp = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
			TargetCharActorComp = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>();
			SocketName = BaseSkillComp.SkillTargetSocket;
		}
		else
		{
			switch (blackBoardType)
			{
			case EAnsBranchTargetBlackboardType.EntityId:
			{
				int? num = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)BaseActorComp).Entity).Id, blackboardKey);
				if (!num.HasValue || num.Value <= 0)
				{
					num = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)((EntityComponent)BaseActorComp).Entity).Id, blackboardKey);
					if (!num.HasValue || num.Value <= 0)
					{
						return false;
					}
				}
				Entity val = EntitySystem.Instance.Get(num.Value);
				if (val == null || !((ObjectBase)val).Valid)
				{
					return false;
				}
				BaseActorComponent? targetBaseActorComp3 = TargetBaseActorComp;
				if (targetBaseActorComp3 != null)
				{
					Entity entity3 = ((EntityComponent)targetBaseActorComp3).Entity;
					if (((entity3 != null) ? new bool?(((ObjectBase)entity3).Valid) : ((bool?)null)) == true && ((ObjectBase)((EntityComponent)TargetBaseActorComp).Entity).Id == ((ObjectBase)val).Id)
					{
						return true;
					}
				}
				TargetBaseActorComp = val.GetComponent<BaseActorComponent>();
				TargetCharActorComp = val.GetComponent<CharacterActorComponent>();
				SocketName = blackBoardSocket;
				break;
			}
			case EAnsBranchTargetBlackboardType.Location:
			{
				Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)((EntityComponent)BaseActorComp).Entity).Id, blackboardKey);
				if (vectorValueByEntity == null)
				{
					return false;
				}
				TargetPos = Vector.Create((IVector)(object)vectorValueByEntity);
				break;
			}
			default:
				return false;
			}
		}
		LastLocation.DeepCopy(BaseActorComp.LastActorLocation);
		return true;
	}

	public void Clear()
	{
		BaseActorComp = null;
		BaseUnifiedComp = null;
		BaseSkillComp = null;
		TargetBaseActorComp = null;
		TargetCharActorComp = null;
		TargetPos = null;
		SocketName = "";
	}
}
