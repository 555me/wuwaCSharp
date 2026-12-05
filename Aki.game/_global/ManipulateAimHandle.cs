using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class ManipulateAimHandle : HudUnitHandleBase
{
	private ManipulateAimUnit? ManipulateAimUnit;

	private CharacterActorComponent? TargetActorComponent;

	private USkeletalMeshComponent? TargetSkeletalMesh;

	private Nullable TargetSocketName;

	private bool HasTargetSocketName;

	private bool TargetIsWeakness;

	private string? ResId;

	protected override void OnDestroyed()
	{
		DestroyManipulateAimUnit();
		ManipulateAimUnit = null;
		TargetActorComponent = null;
		TargetSkeletalMesh = null;
		HasTargetSocketName = false;
	}

	protected override void OnTick(float delta)
	{
		RefreshScreenPosition();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool, Entity, bool>(EEventName.OnManipulateSwitchToNewTarget, OnSwitchToNewTarget);
		EventSystem.Instance.Add<float, string>(EEventName.OnManipulateStartChanting, OnManipulateStart);
		EventSystem.Instance.Add<Entity, CharacterPart>(EEventName.ManipulateStartLockCastTarget, OnManipulateStartLockCastTarget);
		EventSystem.Instance.Add(EEventName.ManipulateEndLockCastTarget, (Action)OnManipulateEndLockCastTarget);
		EventSystem.Instance.Add(EEventName.HiddenManipulateUI, (Action)OnManipulateEnded);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<bool, Entity, bool>(EEventName.OnManipulateSwitchToNewTarget, OnSwitchToNewTarget);
		EventSystem.Instance.Remove<float, string>(EEventName.OnManipulateStartChanting, OnManipulateStart);
		EventSystem.Instance.Remove<Entity, CharacterPart>(EEventName.ManipulateStartLockCastTarget, OnManipulateStartLockCastTarget);
		EventSystem.Instance.Remove(EEventName.ManipulateEndLockCastTarget, (Action)OnManipulateEndLockCastTarget);
		EventSystem.Instance.Remove(EEventName.HiddenManipulateUI, (Action)OnManipulateEnded);
	}

	private void OnSwitchToNewTarget(bool isActive, Entity? entity, bool isCastTarget)
	{
		if (!isActive && TargetActorComponent == null)
		{
			ManipulateAimUnit?.PlayCloseAnim();
		}
	}

	private void OnManipulateStart(float time, string resId)
	{
		ResId = resId;
		if (ManipulateAimUnit == null)
		{
			NewManipulateAimUnit();
		}
		else if (ManipulateAimUnit.ResourceId != ResId)
		{
			DestroyManipulateAimUnit();
			NewManipulateAimUnit();
		}
		else
		{
			RefreshScreenPosition();
			RefreshWeakness();
			ManipulateAimUnit.PlayStartAnim();
		}
	}

	private void OnManipulateStartLockCastTarget(Entity lockEntity, CharacterPart lockPart)
	{
		if (lockEntity != null)
		{
			TargetActorComponent = lockEntity.GetComponent<CharacterActorComponent>();
			CharacterActorComponent? targetActorComponent = TargetActorComponent;
			TargetSkeletalMesh = ((targetActorComponent != null) ? ((ACharacter)targetActorComponent.Actor).Mesh : null);
			TargetSocketName = lockPart?.PartSocketName;
			HasTargetSocketName = true;
			TargetIsWeakness = lockPart?.IsWeakness ?? false;
			if (ManipulateAimUnit == null)
			{
				NewManipulateAimUnit();
			}
			else if (ManipulateAimUnit.ResourceId != ResId)
			{
				DestroyManipulateAimUnit();
				NewManipulateAimUnit();
			}
			else
			{
				RefreshScreenPosition();
				RefreshWeakness();
			}
		}
	}

	private void OnManipulateEndLockCastTarget()
	{
		TargetActorComponent = null;
		TargetSkeletalMesh = null;
		HasTargetSocketName = false;
		ManipulateAimUnit?.SetTargetAimVisible(isVisible: false);
	}

	private void OnManipulateEnded()
	{
		TargetActorComponent = null;
		TargetSkeletalMesh = null;
		HasTargetSocketName = false;
		ResId = null;
		ManipulateAimUnit?.PlayCloseAnim();
	}

	private void NewManipulateAimUnit()
	{
		if (string.IsNullOrEmpty(ResId))
		{
			return;
		}
		NewHudUnitWithReturn(typeof(ManipulateAimUnit), ResId, out ManipulateAimUnit, showAfterCreate: true, (ManipulateAimUnit _) =>
		{
			if (ResId != ManipulateAimUnit?.ResourceId)
			{
				DestroyManipulateAimUnit();
			}
			else
			{
				ManipulateAimUnit?.SetCloseAnimCallback(DestroyManipulateAimUnit);
				RefreshScreenPosition();
				RefreshWeakness();
			}
		});
		EventSystem.Instance.Emit<bool, ECameraAimVisibleReason, string, string>(EEventName.SetCameraAimVisible, p1: false, ECameraAimVisibleReason.InManipulate, null, null);
	}

	private void DestroyManipulateAimUnit()
	{
		if (ManipulateAimUnit != null)
		{
			DestroyHudUnit(ManipulateAimUnit);
			ManipulateAimUnit = null;
			EventSystem.Instance.Emit<bool, ECameraAimVisibleReason, string, string>(EEventName.SetCameraAimVisible, p1: true, ECameraAimVisibleReason.InManipulate, null, null);
		}
	}

	private void RefreshScreenPosition()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (ManipulateAimUnit == null || ManipulateAimUnit.InAsyncLoading())
		{
			return;
		}
		Nullable targetLocation = GetTargetLocation();
		if (!targetLocation.HasValue)
		{
			ManipulateAimUnit.SetTargetAimVisible(isVisible: false);
			return;
		}
		Nullable val = ProjectWorldToScreen(targetLocation.Value);
		if (!val.HasValue)
		{
			ManipulateAimUnit.SetTargetAimVisible(isVisible: false);
			return;
		}
		ManipulateAimUnit.SetTargetItemOffset(val.Value.X, val.Value.Y);
		ManipulateAimUnit.SetTargetAimVisible(isVisible: true);
	}

	private void RefreshWeakness()
	{
		if (ManipulateAimUnit != null && !ManipulateAimUnit.InAsyncLoading())
		{
			ManipulateAimUnit.SetIsWeakness(TargetIsWeakness);
		}
	}

	private Nullable GetTargetLocation()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (TargetActorComponent == null)
		{
			return null;
		}
		if (TargetSkeletalMesh != null && HasTargetSocketName)
		{
			FName val = TargetSocketName ?? FNameUtil.EMPTY;
			if (!((USceneComponent)TargetSkeletalMesh).DoesSocketExist(val))
			{
				return TargetActorComponent.ActorLocation;
			}
			return ((USceneComponent)TargetSkeletalMesh).D_GetSocketLocation(val);
		}
		return TargetActorComponent.ActorLocation;
	}
}
