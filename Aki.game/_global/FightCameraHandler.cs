using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Input;
using UnrealEngine;

public class FightCameraHandler : PhotoCameraHandler
{
	private float CameraInitializeFovInner;

	private int MinFov = 60;

	private int MaxFov = 90;

	private float PitchInput;

	private float YawInput;

	private int SourceMaxPitch;

	private int SourceMinPitch;

	public void Init(ACameraActor cameraActor)
	{
		UCameraComponent cameraComponent = cameraActor.CameraComponent;
		CameraInitializeFovInner = cameraComponent.FieldOfView;
		SourceMaxPitch = ConfigCommonParamById.GetIntConfig("CameraSourceMaxPitch").Value;
		SourceMinPitch = ConfigCommonParamById.GetIntConfig("CameraSourceMinPitch").Value;
		MinFov = ConfigCommonParamById.GetIntConfig("CaptureCollectCameraMinFov").Value;
		MaxFov = ConfigCommonParamById.GetIntConfig("CaptureCollectCameraMaxFov").Value;
	}

	public override void Clear()
	{
		CameraController.Instance.MainModel.FightCamera.LogicComponent.DesiredCamera.Fov = CameraInitializeFovInner;
		ClearInput();
	}

	public override float GetCameraInitializeFov()
	{
		return CameraInitializeFovInner;
	}

	public override void SetFov(float fov)
	{
		float fov2 = MathUtils.Instance.Clamp(fov, (float)MinFov, (float)MaxFov);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.DesiredCamera.Fov = fov2;
	}

	public override void AddPitchInput(float pitch)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (pitch != 0f)
		{
			float pitch2 = CameraController.Instance.GetMainPlayerCameraManager().GetCameraRotation().Pitch;
			if ((!(pitch > 0f) || !(pitch2 >= (float)SourceMaxPitch)) && (!(pitch < 0f) || !(pitch2 <= (float)SourceMinPitch)))
			{
				PitchInput = pitch;
			}
		}
	}

	public override void AddYawInput(float yaw)
	{
		if (yaw != 0f)
		{
			YawInput = yaw;
		}
	}

	public override void ApplyCameraDelta()
	{
		if ((PitchInput != 0f || YawInput != 0f) && Global.BaseCharacter != null)
		{
			Entity? entityNoBlueprint = Global.BaseCharacter.GetEntityNoBlueprint();
			CharacterInputComponent characterInputComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterInputComponent>() : null);
			if (characterInputComponent != null)
			{
				characterInputComponent.HandleInputAxis(EInputAxis.LookUp, 0f - PitchInput);
				characterInputComponent.HandleInputAxis(EInputAxis.Turn, YawInput);
			}
			PitchInput = 0f;
			YawInput = 0f;
		}
	}

	public override void ClearInput()
	{
		PitchInput = 0f;
		YawInput = 0f;
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
			obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterInputComponent>() : null);
		}
		CharacterInputComponent characterInputComponent = (CharacterInputComponent)obj;
		if (characterInputComponent != null)
		{
			characterInputComponent.ClearSingleAxisInput(EInputAxis.LookUp, nextFrame: false);
			characterInputComponent.ClearSingleAxisInput(EInputAxis.Turn, nextFrame: false);
		}
	}
}
