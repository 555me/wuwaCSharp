using System;
using Aki.Config;
using UnrealEngine;

public class GameplayCueSkillTargetBeam : GameplayCueBase
{
	private Nullable Socket;

	private GameplayCueBeamCommonItem? BeamItem;

	private FVectorDouble MyOffset;

	private FVectorDouble TargetOffset;

	private FVectorDouble TargetPoint;

	private FTransformDouble TargetTransform;

	protected override void OnInit()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Socket = FNameUtil.GetDynamicFName(CueConfig.Socket);
		Vector value = CueConfig.Location.Value;
		MyOffset = new FVectorDouble((double)value.X, (double)value.Y, (double)value.Z);
		Vector value2 = CueConfig.Rotation.Value;
		TargetOffset = new FVectorDouble((double)value2.X, (double)value2.Y, (double)value2.Z);
		FTransformDouble val = ((AActor)ActorInternal).D_GetTransform();
		TargetPoint = val.TransformPositionNoScale(ref MyOffset);
	}

	protected override void OnTick(float delta)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = (Socket.HasValue ? ((USceneComponent)((ACharacter)ActorInternal).Mesh).D_GetSocketLocation(Socket.Value) : ((AActor)ActorInternal).D_K2_GetActorLocation());
		var (entityHandle, text) = GetTargetAndSocket();
		if (entityHandle != null)
		{
			if (!string.IsNullOrEmpty(text))
			{
				WorldEntity? entity = entityHandle.Entity;
				CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
				if (characterActorComponent != null)
				{
					FVectorDouble val2 = ((USceneComponent)((ACharacter)characterActorComponent.Actor).Mesh).D_GetSocketLocation(FNameUtil.GetDynamicFName(text).Value);
					FQuat actorQuat = characterActorComponent.ActorQuat;
					FVectorDouble actorScale = characterActorComponent.ActorScale;
					_ = TargetTransform;
					TargetTransform.SetLocation(ref val2);
					TargetTransform.SetRotation(ref actorQuat);
					TargetTransform.SetScale3D(ref actorScale);
					TargetPoint = TargetTransform.TransformPositionNoScale(ref TargetOffset);
				}
			}
			else
			{
				WorldEntity? entity2 = entityHandle.Entity;
				BaseActorComponent baseActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
				if (baseActorComponent != null)
				{
					FTransformDouble actorTransform = baseActorComponent.ActorTransform;
					TargetPoint = actorTransform.TransformPositionNoScale(ref TargetOffset);
				}
			}
		}
		BeamItem.Tick(new FVectorDouble[2] { val, TargetPoint }, delta);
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

	protected override void OnCreate()
	{
		BeamItem = GameplayCueBeamCommonItem.Spawn(ActorInternal, CueConfig.Path);
	}

	protected override void OnDestroy()
	{
		BeamItem.Destroy();
	}

	public override void OnEnable()
	{
		BeamItem.GetOwner().SetActorHiddenInGame(false);
	}

	public override void OnDisable()
	{
		BeamItem.GetOwner().SetActorHiddenInGame(true);
	}
}
