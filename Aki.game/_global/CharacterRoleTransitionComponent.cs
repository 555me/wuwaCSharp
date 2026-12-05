using CSharpScript.Game;
using UnrealEngine;

public class CharacterRoleTransitionComponent : EntityComponent
{
	private const int CHECK_CHANGE_ROLE_TIME = 1000;

	private CharacterActorComponent? ActorComp;

	private readonly double ControlDistance = 800.0;

	private bool IsInControlArea;

	private double CheckLeftTime;

	private readonly bool OpenChangeRoleState;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		CheckLeftTime = 1000.0;
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!OpenChangeRoleState)
		{
			return;
		}
		CheckLeftTime -= delta;
		if (CheckLeftTime > 0.0)
		{
			return;
		}
		CheckLeftTime = 1000.0;
		if (Global.BaseCharacter == null)
		{
			return;
		}
		FVectorDouble actorLocation = Global.BaseCharacter.CharacterActorComponent.ActorLocation;
		FVectorDouble actorLocation2 = ActorComp.ActorLocation;
		double num = Vector.DistSquared(Vector.Create((IVector)(object)actorLocation), Vector.Create((IVector)(object)actorLocation2));
		IsInControlArea = num < ControlDistance * ControlDistance;
		if (ActorComp.IsAutonomousProxy)
		{
			if (!IsInControlArea)
			{
				Entity val = ChooseController();
				if (val != null && ((ObjectBase)val).Valid)
				{
					CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
					ChangeControlRole(((ObjectBase)val).Id, component.GetPlayerId());
				}
			}
		}
		else if (IsInControlArea)
		{
			int playerId = CreatureModel.Instance.GetPlayerId();
			ChangeControlRole(((ObjectBase)((EntityComponent)this).Entity).Id, playerId);
		}
	}

	private Entity? ChooseController()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			if (allEntity == null || !allEntity.IsInit || (int)((Entity)allEntity.Entity).GetComponent<CreatureDataComponent>().GetEntityType() != 0)
			{
				continue;
			}
			CharacterActorComponent characterActorComponentById = CharacterController.Instance.GetCharacterActorComponentById(allEntity.Id);
			if (characterActorComponentById != null && characterActorComponentById.Actor != Global.BaseCharacter && characterActorComponentById != ActorComp)
			{
				FVectorDouble actorLocation = ActorComp.ActorLocation;
				FVectorDouble actorLocation2 = characterActorComponentById.ActorLocation;
				if (UKismetMathLibrary.D_Vector_DistanceSquared(actorLocation, actorLocation2) < ControlDistance * ControlDistance)
				{
					return (Entity?)(object)allEntity.Entity;
				}
			}
		}
		return null;
	}

	private void ChangeControlRole(int entityId, int playerId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CreatureController.Instance.ChangeEntityRoleRequest(entityId, playerId);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterRoleTransitionComponent characterRoleTransitionComponent = (CharacterRoleTransitionComponent)(object)componentTemplate;
		if (characterRoleTransitionComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		IsInControlArea = characterRoleTransitionComponent.IsInControlArea;
		CheckLeftTime = characterRoleTransitionComponent.CheckLeftTime;
		return true;
	}
}
