using System;
using UnrealEngine;

public class GameplayCueFall : GameplayCueBase
{
	private AActor? IgnoredFloor;

	private bool NeedRetry;

	protected override void OnCreate()
	{
		NeedRetry = !TryFall();
	}

	protected override void OnTick(float delta)
	{
		if (NeedRetry)
		{
			NeedRetry = !TryFall();
		}
	}

	protected override void OnDestroy()
	{
		NeedRetry = false;
		if (IgnoredFloor != null)
		{
			TsBaseCharacter character = GetCharacter();
			if (((character != null) ? ((ACharacter)character).CapsuleComponent : null) != null)
			{
				((UPrimitiveComponent)((ACharacter)character).CapsuleComponent).IgnoreActorWhenMoving(IgnoredFloor, false);
			}
			IgnoredFloor = null;
		}
	}

	private bool TryFall()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter character = GetCharacter();
		if (character == null)
		{
			return true;
		}
		UCharacterMovementComponent characterMovement = ((ACharacter)character).CharacterMovement;
		if (characterMovement == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)29, "Fall 找不到 CharacterMovement，跳过", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityHandle.Id)));
			return true;
		}
		FFindFloorResult currentFloor = characterMovement.CurrentFloor;
		if (!currentFloor.bBlockingHit)
		{
			return false;
		}
		AActor val = currentFloor.HitResult.Actor.Get();
		if (val == null)
		{
			return false;
		}
		string text = ((CueConfig.ParametersLength > 0) ? CueConfig.Parameters(0) : string.Empty);
		if (!string.IsNullOrEmpty(text) && !val.ActorHasTag(FNameUtil.GetDynamicFName(text).Value))
		{
			return true;
		}
		((UPrimitiveComponent)((ACharacter)character).CapsuleComponent).IgnoreActorWhenMoving(val, true);
		IgnoredFloor = val;
		character.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			Context = "[GameplayCueFall.TryFall]"
		});
		return true;
	}

	private TsBaseCharacter? GetCharacter()
	{
		if (!(ActorInternal is TsBaseCharacter result))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)29, "Fall 仅支持角色，跳过", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityHandle.Id)));
			return null;
		}
		return result;
	}
}
