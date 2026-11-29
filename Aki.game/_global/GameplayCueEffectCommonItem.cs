using System;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class GameplayCueEffectCommonItem
{
	private int EffectViewHandle;

	private OneOf<KuroEffectActorHandle, AActor> EffectActor;

	private bool IsVisible = true;

	private readonly ABaseCharacter Owner;

	public readonly FVectorDouble TargetPosition;

	public readonly string[] Paths;

	private GameplayCueEffectCommonItem(ABaseCharacter owner, FVectorDouble targetPosition, string[] paths)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		TargetPosition = targetPosition;
		Paths = paths;
	}

	public static GameplayCueEffectCommonItem? Spawn(ABaseCharacter owner, FVectorDouble targetPosition, string[] paths)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		GameplayCueEffectCommonItem gameplayCueEffectCommonItem = new GameplayCueEffectCommonItem(owner, targetPosition, paths);
		int num = gameplayCueEffectCommonItem.CreateEffect();
		if (EffectSystem.Instance.IsValid(num))
		{
			gameplayCueEffectCommonItem.EffectViewHandle = num;
			gameplayCueEffectCommonItem.SetVisible(visible: false);
			return gameplayCueEffectCommonItem;
		}
		return null;
	}

	public void Destroy()
	{
		EffectActor.Clear();
		if (EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectViewHandle, "[GameplayCueEffectCommonItem.Destroy]", immediately: true);
		}
	}

	public void Refresh(bool visible, Vector? location = null, Rotator? rotation = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		SetVisible(visible);
		if (!visible)
		{
			return;
		}
		if (location != null && rotation != null)
		{
			EffectActor.D_K2_SetActorLocationAndRotation(location.ToUeVector(false), rotation.ToUeRotator(), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
			return;
		}
		if (location != null)
		{
			EffectActor.D_K2_SetActorLocation(location.ToUeVector(false), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
		}
		if (rotation != null)
		{
			EffectActor.K2_SetActorRotation(rotation.ToUeRotator(), bTeleportPhysics: false);
		}
	}

	public void SetVisible(bool visible)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (IsVisible != visible)
		{
			IsVisible = visible;
			EffectActor.SetActorHiddenInGame(!visible);
		}
	}

	private int CreateEffect()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (Paths.Length == 0)
		{
			return 0;
		}
		EffectSystem instance = EffectSystem.Instance;
		UObject owner = (UObject)(object)Owner;
		Nullable transform = new FTransformDouble(ref TargetPosition);
		string path = Paths[0];
		ABaseCharacter owner2 = Owner;
		int entityId = default;
		if (!(owner2 is TsBaseCharacter tsBaseCharacter))
		{
			if (owner2 is TsBaseVehicle tsBaseVehicle)
			{
				entityId = tsBaseVehicle.EntityId;
			}
			else
			{
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(owner2);
			}
		}
		else
		{
			entityId = tsBaseCharacter.EntityId;
		}
		int num = instance.SpawnEffect(owner, in transform, path, "[GameplayCueEffectCommonItem.CreateEffect]", new EffectContext(entityId), EEffectType.Fight);
		EffectActor = EffectSystem.Instance.GetEffectActor(num);
		return num;
	}
}
