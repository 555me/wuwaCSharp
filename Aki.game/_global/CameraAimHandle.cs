using CSharpScript.Game.Common.Event;

public class CameraAimHandle : HudUnitHandleBase
{
	private CameraAimUnit? CameraAimUnit;

	private string? ResId;

	protected override void OnDestroyed()
	{
		ResId = null;
		DestroyCameraAimUnit();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool, ECameraAimVisibleReason, string, string>(EEventName.SetCameraAimVisible, OnSetCameraAimVisible);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<bool, ECameraAimVisibleReason, string, string>(EEventName.SetCameraAimVisible, OnSetCameraAimVisible);
	}

	private void OnSetCameraAimVisible(bool bVisible, ECameraAimVisibleReason reason, string? resId = null, string? cameraName = null)
	{
		if (cameraName != null && cameraName != "MainCamera")
		{
			return;
		}
		if (bVisible && reason == ECameraAimVisibleReason.Default)
		{
			if (ResId != resId)
			{
				ResId = resId;
			}
			if (CameraAimUnit == null)
			{
				NewCameraAimUnit();
				return;
			}
			if (CameraAimUnit.ResourceId != ResId)
			{
				DestroyCameraAimUnit();
				NewCameraAimUnit();
				return;
			}
		}
		if (CameraAimUnit != null)
		{
			CameraAimUnit.SetVisible(bVisible, (int)reason);
		}
	}

	private void NewCameraAimUnit()
	{
		if (ResId == null || ResId.Length == 0)
		{
			return;
		}
		NewHudUnitWithReturn(typeof(CameraAimUnit), ResId, out CameraAimUnit, showAfterCreate: true, (CameraAimUnit _) =>
		{
			if (ResId != CameraAimUnit?.ResourceId)
			{
				DestroyCameraAimUnit();
			}
		});
		CameraAimUnit.SetVisible(bVisible: true);
	}

	private void DestroyCameraAimUnit()
	{
		if (CameraAimUnit != null)
		{
			DestroyHudUnit(CameraAimUnit);
			CameraAimUnit = null;
		}
	}
}
