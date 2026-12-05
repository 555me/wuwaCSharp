using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraHookController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	internal enum EBlendState
	{
		Default,
		BlendIn,
		Staying,
		BlendOut
	}

	private GrapplingHookPointComponent? LookAtPoint;

	private GazeParams? GazeParams;

	private EBlendState BlendState;

	private float ElapsedTime;

	private float FadeOutElapsedTime;

	private readonly Vector StartFadeInCameraLookAt = Vector.Create();

	private readonly Vector StartFadeOutCameraLookAt = Vector.Create();

	private Vector LookAt = Vector.Create();

	private bool Enable;

	public override string Name()
	{
		return "HookController";
	}

	public void ApplyCameraHook(GrapplingHookPointComponent point, GrapplingHookPointComponent? currentTarget = null)
	{
		LookAtPoint = point;
		GazeParams = ((currentTarget != null) ? new GazeParams(currentTarget, useGaze2: true) : new GazeParams(point));
		Enable = true;
		OnEnter();
	}

	public void ExitCameraHook(bool fadeOut = true)
	{
		Enable = false;
		if (BlendState != EBlendState.Default)
		{
			OnExit(fadeOut);
		}
	}

	private void OnEnter()
	{
		BlendState = EBlendState.BlendIn;
		ElapsedTime = 0f;
		FadeOutElapsedTime = 0f;
		StartFadeInCameraLookAt.DeepCopy(Camera.CameraForward);
		if (GazeParams.LockCamera)
		{
			CameraModel.FightCamera.LogicComponent.CameraInputController.Lock(this);
			CameraModel.FightCamera.LogicComponent.CameraFocusController.Lock(this);
		}
	}

	protected override bool UpdateCustomEnableCondition()
	{
		return Enable;
	}

	protected override void UpdateInternal(float delta)
	{
		if (!((EntityComponent)LookAtPoint).Valid)
		{
			ExitCameraHook();
			return;
		}
		ElapsedTime += delta;
		if (Camera.IsModifiedArmRotationPitch || Camera.IsModifiedArmRotationYaw || Camera.IsModifiedArmLength)
		{
			OnExit();
		}
		CalcLookAt();
		switch (BlendState)
		{
		case EBlendState.BlendIn:
		{
			float num2 = ((GazeParams.FadeInTime > 0f) ? (ElapsedTime / GazeParams.FadeInTime) : 1f);
			num2 = MathUtils.Instance.Clamp(num2, 0f, 1f);
			UpdateFadeIn(num2);
			if (ElapsedTime > GazeParams.FadeInTime)
			{
				BlendState = EBlendState.Staying;
			}
			break;
		}
		case EBlendState.Staying:
			UpdateStaying();
			if (GazeParams.StayTime >= 0f && ElapsedTime > GazeParams.FadeInTime + GazeParams.StayTime)
			{
				if (!GazeParams.FadeOutTime.HasValue)
				{
					BlendState = EBlendState.Default;
					OnExit();
				}
				else
				{
					BlendState = EBlendState.BlendOut;
					StartFadeOutCameraLookAt.DeepCopy(Camera.CameraForward);
				}
			}
			break;
		case EBlendState.BlendOut:
		{
			FadeOutElapsedTime += delta;
			float num = ((GazeParams.FadeOutTime.Value > 0f) ? (FadeOutElapsedTime / GazeParams.FadeOutTime.Value) : 1f);
			num = MathUtils.Instance.Clamp(num, 0f, 1f);
			UpdateFadeOut(num);
			if (FadeOutElapsedTime > GazeParams.FadeOutTime)
			{
				BlendState = EBlendState.Default;
				OnExit();
			}
			break;
		}
		}
	}

	protected override void UpdateDeactivateInternal(float delta)
	{
		if (BlendState == EBlendState.BlendOut)
		{
			FadeOutElapsedTime += delta;
			float num = ((GazeParams.FadeOutTime.Value > 0f) ? (FadeOutElapsedTime / GazeParams.FadeOutTime.Value) : 1f);
			num = MathUtils.Instance.Clamp(num, 0f, 1f);
			UpdateFadeOut(num);
			if (FadeOutElapsedTime > GazeParams.FadeOutTime)
			{
				BlendState = EBlendState.Default;
				OnExit();
			}
		}
	}

	private void UpdateFadeIn(float alpha)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create();
		Vector.LerpSin(StartFadeInCameraLookAt, LookAt, alpha, val);
		FVectorDouble val2 = val.ToUeVector(false);
		FRotator val3 = val2.Rotation();
		Camera.DesiredCamera.ArmRotation.DeepCopy(ref val3);
		Camera.IsModifiedArmRotationPitch = true;
		Camera.IsModifiedArmRotationYaw = true;
	}

	private void UpdateStaying()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = LookAt.ToUeVector(false);
		FRotator val2 = val.Rotation();
		Camera.DesiredCamera.ArmRotation.DeepCopy(ref val2);
		Camera.IsModifiedArmRotationPitch = true;
		Camera.IsModifiedArmRotationYaw = true;
	}

	private void UpdateFadeOut(float alpha)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create();
		Vector.LerpSin(StartFadeOutCameraLookAt, StartFadeInCameraLookAt, alpha, val);
		FVectorDouble val2 = val.ToUeVector(false);
		FRotator val3 = val2.Rotation();
		Camera.DesiredCamera.ArmRotation.DeepCopy(ref val3);
		Camera.IsModifiedArmRotationPitch = true;
		Camera.IsModifiedArmRotationYaw = true;
	}

	private void CalcLookAt()
	{
		Vector hookLocation = LookAtPoint.HookLocation;
		Vector playerLocation = Camera.PlayerLocation;
		hookLocation.Subtraction(playerLocation, LookAt);
		LookAt.Normalize(9.99999993922529E-09);
		if (Math.Abs(LookAt.X) < 1E-08 && Math.Abs(LookAt.Y) < 1E-08)
		{
			LookAt = Vector.ZeroVectorProxy;
		}
	}

	private void OnExit(bool fadeOut = true)
	{
		Enable = false;
		EBlendState blendState = BlendState;
		if ((uint)(blendState - 1) <= 1u)
		{
			GrapplingHookPointComponent? lookAtPoint = LookAtPoint;
			if (lookAtPoint != null && ((EntityComponent)lookAtPoint).Valid)
			{
				GazeParams? gazeParams = GazeParams;
				if (gazeParams != null && gazeParams.FadeOutTime.HasValue)
				{
					BlendState = EBlendState.BlendOut;
					FadeOutElapsedTime = (fadeOut ? 0f : GazeParams.FadeOutTime.Value);
					StartFadeOutCameraLookAt.DeepCopy(Camera.CameraForward);
					return;
				}
			}
		}
		CameraModel.FightCamera.LogicComponent.CameraInputController.Unlock(this);
		CameraModel.FightCamera.LogicComponent.CameraFocusController.Unlock(this);
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "LookAtPoint":
			value = LookAtPoint;
			return true;
		case "GazeParams":
			value = GazeParams;
			return true;
		case "BlendState":
			value = BlendState;
			return true;
		case "ElapsedTime":
			value = ElapsedTime;
			return true;
		case "FadeOutElapsedTime":
			value = FadeOutElapsedTime;
			return true;
		case "StartFadeInCameraLookAt":
			value = StartFadeInCameraLookAt;
			return true;
		case "StartFadeOutCameraLookAt":
			value = StartFadeOutCameraLookAt;
			return true;
		case "LookAt":
			value = LookAt;
			return true;
		case "Enable":
			value = Enable;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected Obj, but got Unknown
		switch (key)
		{
		case "LookAtPoint":
			LookAtPoint = (GrapplingHookPointComponent)value;
			break;
		case "GazeParams":
			GazeParams = (GazeParams)value;
			break;
		case "BlendState":
			BlendState = (EBlendState)value;
			break;
		case "ElapsedTime":
		{
			float fadeOutElapsedTime;
			if (value is double num5)
			{
				fadeOutElapsedTime = (float)num5;
			}
			else if (value is float num6)
			{
				fadeOutElapsedTime = num6;
			}
			else if (value is int num7)
			{
				fadeOutElapsedTime = num7;
			}
			else
			{
				fadeOutElapsedTime = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			ElapsedTime = fadeOutElapsedTime;
			break;
		}
		case "FadeOutElapsedTime":
		{
			float fadeOutElapsedTime;
			if (value is double num)
			{
				fadeOutElapsedTime = (float)num;
			}
			else if (value is float num2)
			{
				fadeOutElapsedTime = num2;
			}
			else if (value is int num3)
			{
				fadeOutElapsedTime = num3;
			}
			else
			{
				fadeOutElapsedTime = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			FadeOutElapsedTime = fadeOutElapsedTime;
			break;
		}
		case "LookAt":
			LookAt = (Vector)value;
			break;
		case "Enable":
			Enable = (bool)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("LookAtPoint", LookAtPoint);
		yield return ("GazeParams", GazeParams);
		yield return ("BlendState", BlendState);
		yield return ("ElapsedTime", ElapsedTime);
		yield return ("FadeOutElapsedTime", FadeOutElapsedTime);
		yield return ("StartFadeInCameraLookAt", StartFadeInCameraLookAt);
		yield return ("StartFadeOutCameraLookAt", StartFadeOutCameraLookAt);
		yield return ("LookAt", LookAt);
		yield return ("Enable", Enable);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
