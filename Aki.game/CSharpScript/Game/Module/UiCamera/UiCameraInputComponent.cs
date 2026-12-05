using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraInputComponent : UiCameraComponent
{
	private float YawInput;

	private float PitchInput;

	private float ZoomInput;

	private bool InputActive;

	private bool TickPaused;

	private bool ModeBlocked;

	private bool HasConfiguration;

	private object? BindingOwner;

	private SUiRoleCameraSetting CameraSettingConfig;

	private SUiRoleCameraOffsetSetting? CameraOffsetConfig;

	private FVector SourceLocation;

	internal void Bind(object owner, SUiRoleCameraSetting cameraSettingConfig, SUiRoleCameraOffsetSetting? cameraOffsetConfig, FVector sourceLocation)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BindingOwner = owner;
		CameraSettingConfig = cameraSettingConfig;
		CameraOffsetConfig = cameraOffsetConfig;
		SourceLocation = sourceLocation;
		HasConfiguration = true;
		InputActive = true;
		TickPaused = false;
		RefreshConfiguration();
	}

	internal void Unbind(object owner)
	{
		if (BindingOwner == owner)
		{
			BindingOwner = null;
			HasConfiguration = false;
			Deactivate();
		}
	}

	public void Activate()
	{
		BindingOwner = null;
		HasConfiguration = false;
		InputActive = true;
		TickPaused = false;
	}

	public void Deactivate()
	{
		BindingOwner = null;
		InputActive = false;
		ResetInput();
	}

	public void PauseTick()
	{
		TickPaused = true;
		ResetInput();
	}

	public void ResumeTick()
	{
		TickPaused = false;
	}

	public void AddZoomInput(float value)
	{
		if (CanReceiveInput())
		{
			ZoomInput += value;
		}
	}

	internal void AddZoomInput(object owner, float value)
	{
		if (CanReceiveInput(owner))
		{
			ZoomInput += value;
		}
	}

	public void AddYawInput(float value)
	{
		if (CanReceiveInput())
		{
			YawInput += value;
		}
	}

	internal void AddYawInput(object owner, float value)
	{
		if (CanReceiveInput(owner))
		{
			YawInput += value;
		}
	}

	public void AddPitchInput(float value)
	{
		if (CanReceiveInput())
		{
			PitchInput += value;
		}
	}

	internal void AddPitchInput(object owner, float value)
	{
		if (CanReceiveInput(owner))
		{
			PitchInput += value;
		}
	}

	internal void SetModeBlocked(bool blocked)
	{
		ModeBlocked = blocked;
		if (blocked)
		{
			ResetInput();
		}
	}

	public override void Tick(float deltaTime)
	{
		if (CanReceiveInput())
		{
			Mode.GetComponent<UiCameraLogicComponent>().ApplyInput(YawInput, PitchInput, ZoomInput, deltaTime);
			ResetInput();
		}
	}

	protected override void OnEnterMode()
	{
		if (BindingOwner != null && HasConfiguration)
		{
			InputActive = true;
			RefreshConfiguration();
		}
	}

	protected override void OnExitMode()
	{
		InputActive = false;
		ResetInput();
	}

	public override void Clear()
	{
		Deactivate();
		HasConfiguration = false;
	}

	internal void RefreshConfiguration()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (InputActive && HasConfiguration)
		{
			UiCameraLogicComponent component = Mode.GetComponent<UiCameraLogicComponent>();
			component.InitDataByConfig(CameraSettingConfig);
			component.SetNeedFloorReflection(state: true);
			if (CameraOffsetConfig.HasValue)
			{
				SUiRoleCameraOffsetSetting value = CameraOffsetConfig.Value;
				component.UpdateData(SourceLocation, value.镜头浮动最大高度, value.镜头浮动最低高度, value.镜头浮动最长臂长, value.镜头浮动最短臂长);
			}
			else
			{
				component.UpdateData(SourceLocation, 0f, 0f, 0f, 0f);
			}
		}
	}

	private void ResetInput()
	{
		YawInput = 0f;
		PitchInput = 0f;
		ZoomInput = 0f;
	}

	internal bool CanReceiveInput()
	{
		if (InputActive && !TickPaused)
		{
			return !ModeBlocked;
		}
		return false;
	}

	internal bool CanReceiveInput(object owner)
	{
		if (BindingOwner == owner)
		{
			return CanReceiveInput();
		}
		return false;
	}
}
