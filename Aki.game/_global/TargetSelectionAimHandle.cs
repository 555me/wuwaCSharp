using System;
using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;

public class TargetSelectionAimHandle : HudUnitHandleBase
{
	private FollowShootVisionCarUnit? AimUnit;

	private EntityHandle? EntityHandle;

	private readonly Vector2D ScreenPos = new Vector2D();

	private int LockOnTargetEntityId;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		NewCameraAimUnit();
		RefreshEntity(BattleUiModel.Instance.GetCurRoleData()?.EntityHandle);
	}

	private void RefreshEntity(EntityHandle? entityHandle)
	{
		if (entityHandle != EntityHandle)
		{
			if (entityHandle == null || !entityHandle.Valid)
			{
				EntityHandle = null;
			}
			else
			{
				EntityHandle = entityHandle;
			}
		}
	}

	protected override void OnDestroyed()
	{
		DestroyCameraAimUnit();
	}

	protected override void OnAddEvents()
	{
	}

	protected override void OnRemoveEvents()
	{
	}

	protected override void OnTick(float delta)
	{
		RefreshAimStatus(delta);
	}

	private void NewCameraAimUnit()
	{
		NewHudUnitWithReturn(typeof(FollowShootVisionCarUnit), "UiView_VisionCarSight", out AimUnit, showAfterCreate: true, (FollowShootVisionCarUnit _) =>
		{
			AimUnit?.SetActive(true);
		});
		AimUnit?.SetVisible(bVisible: true);
	}

	private void DestroyCameraAimUnit()
	{
		if (AimUnit != null)
		{
			DestroyHudUnit(AimUnit);
			AimUnit = null;
		}
	}

	private void RefreshAimStatus(float deltaTime)
	{
		FollowShootVisionCarUnit? aimUnit = AimUnit;
		if (aimUnit == null || !aimUnit.GetVisible())
		{
			return;
		}
		bool flag = false;
		int num = 0;
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle != null && entityHandle.Valid)
		{
			int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(EntityHandle.Id, "TargetEntityId");
			if (intValueByEntity.HasValue)
			{
				EntityHandle handle = CharacterModel.Instance.GetHandle(intValueByEntity.Value);
				if (handle != null && handle.Valid)
				{
					num = intValueByEntity.Value;
					flag = true;
					RefreshTargetPosition(handle);
				}
			}
		}
		bool isTargetChanged = num != LockOnTargetEntityId;
		if (flag)
		{
			LockOnTargetEntityId = num;
		}
		AimUnit.SetTargetAimVisible(flag, isTargetChanged);
	}

	private bool RefreshTargetPosition(EntityHandle target)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ((Entity)target.Entity).GetComponent<BaseActorComponent>()?.Owner;
		if (val == null)
		{
			return false;
		}
		Nullable lockOnTargetLocation = LockOnUtils.GetLockOnTargetLocation(val);
		if (!lockOnTargetLocation.HasValue)
		{
			return false;
		}
		if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(lockOnTargetLocation.Value, ScreenPos))
		{
			return false;
		}
		AimUnit.SetTargetItemOffset((float)ScreenPos.X, (float)ScreenPos.Y);
		return true;
	}

	public TargetSelectionAimHandle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
