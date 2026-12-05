using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalFieldAbility : LevelEntityAbilityBase
{
	private int LastEntityId;

	public override bool NeedTickInternal => true;

	public PlayerElementalFieldAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate)
		: base(Type, TickPhase, TickOrder, NeedTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>() != null;
	}

	public override bool ShouldActivate(Entity entity)
	{
		if (entity.GetComponent<PlayerElementalCasketComponent>().FieldOpened)
		{
			return GameModeModel.Instance.WorldDone;
		}
		return false;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !entity.GetComponent<PlayerElementalCasketComponent>().FieldOpened;
	}

	public override void OnActivated(Entity entity)
	{
		UKuroFastCollisionShapeComponent fieldShapeComp = entity.GetComponent<PlayerElementalCasketComponent>().FieldShapeComp;
		if (fieldShapeComp != null && ((UnrealObject)fieldShapeComp).IsValid())
		{
			ElementalCasketController.Instance.RegisterField(((ObjectBase)entity).Id, fieldShapeComp);
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		LastEntityId = 0;
		ElementalCasketController.Instance.UnregisterField(((ObjectBase)entity).Id);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.IsInit || getCurrentEntity.Id == LastEntityId)
		{
			return;
		}
		USkeletalMeshComponent val = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>()?.SkeletalMesh;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		PlayerElementalCasketComponent component = entity.GetComponent<PlayerElementalCasketComponent>();
		UKuroFastCollisionShapeComponent val2 = component.FieldShapeComp;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			val2 = component.CreateShape();
			if (val2 == null)
			{
				return;
			}
			val2.Kind = (ECollisionShapeKind)0;
			val2.Channel = TEnumAsByte<ECollisionChannel>.op_Implicit(ElementalCasketDefine.playerFieldChannel);
			val2.QueryMask = ElementalCasketDefine.PLAYER_FIELD_QUERY_MASK;
			val2.Radius = component.Config.FieldRadius;
			val2.CenterSource = (EKuroFastCollisionCenterSource)2;
			val2.RotationSource = (EKuroFastCollisionRotationSource)2;
			component.FieldShapeComp = val2;
			ElementalCasketController.Instance.RegisterField(((ObjectBase)entity).Id, val2);
		}
		val2.SceneComponent = new TWeakObjectPtr<USceneComponent>((USceneComponent)(object)val);
		LastEntityId = getCurrentEntity.Id;
	}
}
