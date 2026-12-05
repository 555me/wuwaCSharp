using CSharpScript.Game.Effect;
using UnrealEngine;

public class GameplayCueTargetEffect : GameplayCueEffect
{
	private EntityHandle? CurrentTarget;

	private string CurrentTargetSocket = string.Empty;

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		CheckTargetChanged();
	}

	protected override void SetTargetMeshAndSocket()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		(EntityHandle? Target, string TargetSocket) targetAndSocket = GetTargetAndSocket();
		EntityHandle item = targetAndSocket.Target;
		string item2 = targetAndSocket.TargetSocket;
		CurrentTarget = item;
		CurrentTargetSocket = item2;
		if (item != null)
		{
			WorldEntity? entity = item.Entity;
			if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
			{
				CharacterActorComponent component = ((Entity)item.Entity).GetComponent<CharacterActorComponent>();
				if (component != null)
				{
					TargetMesh = ((ACharacter)component.Actor).Mesh;
					string text = ((!string.IsNullOrEmpty(item2)) ? item2 : CueConfig.Socket);
					TargetSocket = FNameUtil.GetDynamicFName(text).Value;
					USkeletalMeshComponent? targetMesh = TargetMesh;
					if (targetMesh == null || !((USceneComponent)targetMesh).DoesSocketExist(TargetSocket))
					{
						TargetSocket = CharacterNameDefines.Instance.HIT_CASE_NAME;
					}
					return;
				}
			}
		}
		TargetMesh = ((ACharacter)ActorInternal).Mesh;
		TargetSocket = FNameUtil.GetDynamicFName(CueConfig.Socket).Value;
		USkeletalMeshComponent? targetMesh2 = TargetMesh;
		if (targetMesh2 == null || !((USceneComponent)targetMesh2).DoesSocketExist(TargetSocket))
		{
			TargetSocket = CharacterNameDefines.Instance.HIT_CASE_NAME;
		}
	}

	protected override void AttachEffect(bool onChangeRole = false)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			return;
		}
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(EffectViewHandle);
		if (!effectActor.IsValid())
		{
			return;
		}
		EntityHandle? currentTarget = CurrentTarget;
		if (currentTarget != null)
		{
			WorldEntity? entity = currentTarget.Entity;
			if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
			{
				effectActor.SetActorHiddenInGame(hiddenInGame: false);
				effectActor.K2_AttachToComponent((USceneComponent?)(object)TargetMesh, TargetSocket, (EAttachmentRule)(byte)CueConfig.LocRule, (EAttachmentRule)(byte)CueConfig.RotaRule, (EAttachmentRule)(byte)CueConfig.SclRule, bWeldSimulatedBodies: false);
				return;
			}
		}
		effectActor.SetActorHiddenInGame(hiddenInGame: true);
	}

	private (EntityHandle? Target, string TargetSocket) GetTargetAndSocket()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (GameplayCueController.GetTargetSourceType(CueConfig) == ETargetSourceType.Skill)
		{
			return GetSkillTargetAndSocket();
		}
		return GetLockOnTargetAndSocket();
	}

	private (EntityHandle? Target, string TargetSocket) GetLockOnTargetAndSocket()
	{
		EntityHandle item = null;
		string item2 = string.Empty;
		WorldEntity? entity = EntityHandle.Entity;
		CharacterLockOnComponent characterLockOnComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterLockOnComponent>() : null);
		WorldEntity? entity2 = EntityHandle.Entity;
		CharacterActorComponent characterActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
		if (characterLockOnComponent != null && characterActorComponent != null && characterActorComponent.IsAutonomousProxy)
		{
			item = characterLockOnComponent.GetCurrentTarget();
			item2 = characterLockOnComponent.GetCurrentTargetSocketName();
		}
		else
		{
			WorldEntity? entity3 = EntityHandle.Entity;
			CharacterSkillComponent characterSkillComponent = ((entity3 != null) ? ((Entity)entity3).GetComponent<CharacterSkillComponent>() : null);
			if (characterSkillComponent != null)
			{
				item = characterSkillComponent.SkillTarget;
				item2 = characterSkillComponent.SkillTargetSocket;
			}
		}
		return (Target: item, TargetSocket: item2);
	}

	private (EntityHandle? Target, string TargetSocket) GetSkillTargetAndSocket()
	{
		EntityHandle item = null;
		string item2 = string.Empty;
		WorldEntity? entity = EntityHandle.Entity;
		CharacterSkillComponent characterSkillComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent != null)
		{
			item = characterSkillComponent.SkillTarget;
			item2 = characterSkillComponent.SkillTargetSocket;
		}
		return (Target: item, TargetSocket: item2);
	}

	private void CheckTargetChanged()
	{
		var (entityHandle, text) = GetTargetAndSocket();
		if (entityHandle != CurrentTarget || !(text == CurrentTargetSocket))
		{
			RefreshEffectStatus(onChangeRole: false);
		}
	}
}
