using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerElementalDetectableAbility : LevelEntityAbilityBase
{
	private int LastEntityId;

	public override bool NeedTickInternal => true;

	public PlayerElementalDetectableAbility(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate)
		: base(Type, TickPhase, TickOrder, NeedTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		return entity.GetComponent<PlayerElementalCasketComponent>() != null;
	}

	public override bool ShouldActivate(Entity entity)
	{
		return GameModeModel.Instance.WorldDone;
	}

	public override void OnActivated(Entity entity)
	{
		UKuroFastCollisionShapeComponent detectableShapeComp = entity.GetComponent<PlayerElementalCasketComponent>().DetectableShapeComp;
		if (detectableShapeComp != null && ((UnrealObject)detectableShapeComp).IsValid())
		{
			ElementalCasketController.Instance.RegisterDetectable(((ObjectBase)entity).Id, new List<UObject> { (UObject)(object)detectableShapeComp });
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		LastEntityId = 0;
		ElementalCasketController.Instance.UnregisterDetectable(((ObjectBase)entity).Id);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.IsInit || getCurrentEntity.Id == LastEntityId)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = component.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).CapsuleComponent : null);
		}
		UCapsuleComponent val = (UCapsuleComponent)obj;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		PlayerElementalCasketComponent component2 = entity.GetComponent<PlayerElementalCasketComponent>();
		UKuroFastCollisionShapeComponent val2 = component2.DetectableShapeComp;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			val2 = component2.CreateShape();
			if (val2 == null)
			{
				return;
			}
			val2.Kind = (ECollisionShapeKind)2;
			val2.Channel = TEnumAsByte<ECollisionChannel>.op_Implicit(ElementalCasketDefine.playerDetectableChannel);
			val2.QueryMask = ElementalCasketDefine.PLAYER_DETECTABLE_QUERY_MASK;
			val2.CenterSource = (EKuroFastCollisionCenterSource)2;
			val2.RotationSource = (EKuroFastCollisionRotationSource)2;
			component2.DetectableShapeComp = val2;
			ElementalCasketController.Instance.RegisterDetectable(((ObjectBase)entity).Id, new List<UObject> { (UObject)(object)val2 });
		}
		val2.SceneComponent = new TWeakObjectPtr<USceneComponent>((USceneComponent)(object)val);
		LastEntityId = getCurrentEntity.Id;
	}
}
