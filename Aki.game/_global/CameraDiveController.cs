using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraDiveController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	public enum EDivingCameraState
	{
		Waiting,
		Adjusting,
		Fading
	}

	public enum EDivingInputDirection
	{
		None,
		Up,
		Down
	}

	private const float DefaultVerticalInputAngle = 5f;

	private const float DefaultAdjustDelayTime = 1f;

	private const float DefaultTargetUpPitch = 85f;

	private const float DefaultTargetDownPitch = -85f;

	private const float DefaultAngularSpeed = 60f;

	private const float InputStickyTime = 0.1f;

	private const float DirectionSwitchDelay = 0.15f;

	private const float FadeOutDuration = 0.1f;

	private const float MinTargetPitch = -90f;

	private const float MaxTargetPitch = 90f;

	private const float MaxVerticalInputAngle = 89.9f;

	public float DivingCameraTargetUpPitch = 85f;

	public float DivingCameraTargetDownPitch = -85f;

	public float DivingCameraAngularSpeed = 60f;

	public float DivingCameraAdjustDelayTime = 1f;

	private EDivingCameraState DivingCameraState;

	private EDivingInputDirection InputDirection;

	private EDivingInputDirection PendingInputDirection;

	private EDivingInputDirection LastAdjustDirection;

	private EDivingInputDirection WaitingDirection;

	private float StateElapsedTime;

	private float PendingDirectionTime;

	private float InputReleaseTime;

	private readonly Rotator CameraRotationInGravity = Rotator.Create();

	public override string Name()
	{
		return "DiveController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraDive.潜水修正目标仰角, "DivingCameraTargetUpPitch");
		SetConfigMap(EFightCameraDive.潜水修正目标俯角, "DivingCameraTargetDownPitch");
		SetConfigMap(EFightCameraDive.潜水角度修正速度, "DivingCameraAngularSpeed");
		SetConfigMap(EFightCameraDive.触发修正的输入时间, "DivingCameraAdjustDelayTime");
		RegisterPairConfigKey(EFightCameraDive.潜水修正目标俯角, EFightCameraDive.潜水修正目标仰角);
	}

	protected override void OnEnable()
	{
		ResetInputTracking();
		SwitchState(EDivingCameraState.Waiting);
		Camera.CameraAdjustController.Lock(this);
		Camera.CameraAutoController.Lock(this);
		Camera.CameraSidestepController.Lock(this);
		Camera.CameraClimbController.Lock(this);
	}

	protected override void OnDisable()
	{
		Camera.CameraAdjustController.Unlock(this);
		Camera.CameraAutoController.Unlock(this);
		Camera.CameraSidestepController.Unlock(this);
		Camera.CameraClimbController.Unlock(this);
		ResetInputTracking();
		SwitchState(EDivingCameraState.Waiting);
	}

	protected override bool UpdateCustomEnableCondition()
	{
		return Camera.IsInDivingState();
	}

	protected override void UpdateInternal(float deltaTime)
	{
		RefreshInputDirection(deltaTime);
		if (HasRotationConflict())
		{
			ResetInputTracking();
			SwitchState(EDivingCameraState.Waiting);
			return;
		}
		switch (DivingCameraState)
		{
		case EDivingCameraState.Waiting:
			UpdateWaitingState(deltaTime);
			break;
		case EDivingCameraState.Adjusting:
			UpdateAdjustingState(deltaTime);
			break;
		case EDivingCameraState.Fading:
			UpdateFadingState(deltaTime);
			break;
		}
	}

	public override void PostProcessConfig(Dictionary<int, float> config, Dictionary<int, CurveBase> curveConfig)
	{
		base.PostProcessConfig(config, curveConfig);
		DivingCameraTargetUpPitch = Math.Clamp(DivingCameraTargetUpPitch, -90f, 90f);
		DivingCameraTargetDownPitch = Math.Clamp(DivingCameraTargetDownPitch, -90f, 90f);
		DivingCameraAngularSpeed = Math.Max(0f, DivingCameraAngularSpeed);
		DivingCameraAdjustDelayTime = Math.Max(0f, DivingCameraAdjustDelayTime);
	}

	private void RefreshInputDirection(float deltaTime)
	{
		EDivingInputDirection rawInputDirection = ResolveInputDirection(Camera.GetDivingDirection(), Camera.GravityDirect, 5f);
		UpdateInputTracking(rawInputDirection, deltaTime);
	}

	private void UpdateInputTracking(EDivingInputDirection rawInputDirection, float deltaTime)
	{
		if (rawInputDirection == EDivingInputDirection.None)
		{
			PendingInputDirection = EDivingInputDirection.None;
			PendingDirectionTime = 0f;
			if (InputDirection != EDivingInputDirection.None)
			{
				InputReleaseTime += deltaTime;
				if (InputReleaseTime >= 0.1f)
				{
					InputDirection = EDivingInputDirection.None;
				}
			}
			return;
		}
		InputReleaseTime = 0f;
		if (rawInputDirection == InputDirection)
		{
			PendingInputDirection = EDivingInputDirection.None;
			PendingDirectionTime = 0f;
			return;
		}
		if (rawInputDirection != PendingInputDirection)
		{
			PendingInputDirection = rawInputDirection;
			PendingDirectionTime = 0f;
		}
		PendingDirectionTime += deltaTime;
		float num = ((InputDirection == EDivingInputDirection.None) ? 0f : 0.15f);
		if (PendingDirectionTime >= num)
		{
			InputDirection = rawInputDirection;
			PendingInputDirection = EDivingInputDirection.None;
			PendingDirectionTime = 0f;
		}
	}

	private void UpdateWaitingState(float deltaTime)
	{
		if (InputDirection == EDivingInputDirection.None)
		{
			WaitingDirection = EDivingInputDirection.None;
			StateElapsedTime = 0f;
			return;
		}
		if (WaitingDirection != InputDirection)
		{
			WaitingDirection = InputDirection;
			StateElapsedTime = 0f;
			return;
		}
		StateElapsedTime += deltaTime;
		if (StateElapsedTime >= DivingCameraAdjustDelayTime)
		{
			LastAdjustDirection = InputDirection;
			SwitchState(EDivingCameraState.Adjusting);
		}
	}

	private void UpdateAdjustingState(float deltaTime)
	{
		if (InputDirection == EDivingInputDirection.None)
		{
			SwitchState(EDivingCameraState.Fading);
			UpdateFadingState(deltaTime);
		}
		else
		{
			LastAdjustDirection = InputDirection;
			UpdateCameraRotation(deltaTime, 1f);
		}
	}

	private void UpdateFadingState(float deltaTime)
	{
		if (InputDirection != EDivingInputDirection.None)
		{
			LastAdjustDirection = InputDirection;
			SwitchState(EDivingCameraState.Adjusting);
			UpdateCameraRotation(deltaTime, 1f);
		}
		else if (StateElapsedTime >= 0.1f)
		{
			LastAdjustDirection = EDivingInputDirection.None;
			SwitchState(EDivingCameraState.Waiting);
		}
		else
		{
			StateElapsedTime += deltaTime;
			float speedRatio = 1f - Math.Clamp(StateElapsedTime / 0.1f, 0f, 1f);
			UpdateCameraRotation(deltaTime, speedRatio);
		}
	}

	private void SwitchState(EDivingCameraState newState)
	{
		DivingCameraState = newState;
		StateElapsedTime = 0f;
		if (newState == EDivingCameraState.Waiting)
		{
			WaitingDirection = EDivingInputDirection.None;
		}
	}

	private bool HasRotationConflict()
	{
		return Camera.IsModifiedArmRotationPitch;
	}

	private void ResetInputTracking()
	{
		InputDirection = EDivingInputDirection.None;
		PendingInputDirection = EDivingInputDirection.None;
		LastAdjustDirection = EDivingInputDirection.None;
		WaitingDirection = EDivingInputDirection.None;
		PendingDirectionTime = 0f;
		InputReleaseTime = 0f;
	}

	private void UpdateCameraRotation(float deltaTime, float speedRatio)
	{
		if (LastAdjustDirection != EDivingInputDirection.None && !(speedRatio <= 0f))
		{
			CameraUtility.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, CameraRotationInGravity);
			float num = ((LastAdjustDirection == EDivingInputDirection.Up) ? DivingCameraTargetUpPitch : DivingCameraTargetDownPitch);
			double num2 = MathUtils.Instance.StandardizingPitch((double)CameraRotationInGravity.Pitch);
			double value = MathUtils.Instance.WrapAngle((double)num - num2);
			float num3 = DivingCameraAngularSpeed * speedRatio * deltaTime;
			CameraRotationInGravity.Pitch = (float)(num2 + Math.Clamp(value, 0f - num3, num3));
			CameraUtility.SetRotatorInGravity(Camera.DesiredCamera.ArmRotation, CameraRotationInGravity);
			Camera.IsModifiedArmRotationPitch = true;
		}
	}

	private static EDivingInputDirection ResolveInputDirection(Vector moveInput, Vector gravityDirection, float verticalInputAngle)
	{
		double num = moveInput.Size();
		double num2 = gravityDirection.Size();
		if (num <= 1E-08 || num2 <= 1E-08)
		{
			return EDivingInputDirection.None;
		}
		double num3 = (0.0 - Vector.DotProduct(moveInput, gravityDirection)) / (num * num2);
		double num4 = Math.Cos(Math.Clamp(verticalInputAngle, 0f, 89.9f) * ((float)Math.PI / 180f));
		if (Math.Abs(num3) < num4)
		{
			return EDivingInputDirection.None;
		}
		if (!(num3 > 0.0))
		{
			return EDivingInputDirection.Down;
		}
		return EDivingInputDirection.Up;
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "DivingCameraTargetUpPitch":
			value = DivingCameraTargetUpPitch;
			return true;
		case "DivingCameraTargetDownPitch":
			value = DivingCameraTargetDownPitch;
			return true;
		case "DivingCameraAngularSpeed":
			value = DivingCameraAngularSpeed;
			return true;
		case "DivingCameraAdjustDelayTime":
			value = DivingCameraAdjustDelayTime;
			return true;
		case "DivingCameraState":
			value = DivingCameraState;
			return true;
		case "InputDirection":
			value = InputDirection;
			return true;
		case "PendingInputDirection":
			value = PendingInputDirection;
			return true;
		case "LastAdjustDirection":
			value = LastAdjustDirection;
			return true;
		case "WaitingDirection":
			value = WaitingDirection;
			return true;
		case "StateElapsedTime":
			value = StateElapsedTime;
			return true;
		case "PendingDirectionTime":
			value = PendingDirectionTime;
			return true;
		case "InputReleaseTime":
			value = InputReleaseTime;
			return true;
		case "CameraRotationInGravity":
			value = CameraRotationInGravity;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		switch (key)
		{
		case "DivingCameraTargetUpPitch":
		{
			float inputReleaseTime;
			if (value is double num13)
			{
				inputReleaseTime = (float)num13;
			}
			else if (value is float num14)
			{
				inputReleaseTime = num14;
			}
			else if (value is int num15)
			{
				inputReleaseTime = num15;
			}
			else
			{
				inputReleaseTime = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			DivingCameraTargetUpPitch = inputReleaseTime;
			break;
		}
		case "DivingCameraTargetDownPitch":
		{
			float inputReleaseTime;
			if (value is double num5)
			{
				inputReleaseTime = (float)num5;
			}
			else if (value is float num6)
			{
				inputReleaseTime = num6;
			}
			else if (value is int num7)
			{
				inputReleaseTime = num7;
			}
			else
			{
				inputReleaseTime = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			DivingCameraTargetDownPitch = inputReleaseTime;
			break;
		}
		case "DivingCameraAngularSpeed":
		{
			float inputReleaseTime;
			if (value is double num17)
			{
				inputReleaseTime = (float)num17;
			}
			else if (value is float num18)
			{
				inputReleaseTime = num18;
			}
			else if (value is int num19)
			{
				inputReleaseTime = num19;
			}
			else
			{
				inputReleaseTime = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			DivingCameraAngularSpeed = inputReleaseTime;
			break;
		}
		case "DivingCameraAdjustDelayTime":
		{
			float inputReleaseTime;
			if (value is double num9)
			{
				inputReleaseTime = (float)num9;
			}
			else if (value is float num10)
			{
				inputReleaseTime = num10;
			}
			else if (value is int num11)
			{
				inputReleaseTime = num11;
			}
			else
			{
				inputReleaseTime = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			DivingCameraAdjustDelayTime = inputReleaseTime;
			break;
		}
		case "DivingCameraState":
			DivingCameraState = (EDivingCameraState)value;
			break;
		case "InputDirection":
			InputDirection = (EDivingInputDirection)value;
			break;
		case "PendingInputDirection":
			PendingInputDirection = (EDivingInputDirection)value;
			break;
		case "LastAdjustDirection":
			LastAdjustDirection = (EDivingInputDirection)value;
			break;
		case "WaitingDirection":
			WaitingDirection = (EDivingInputDirection)value;
			break;
		case "StateElapsedTime":
		{
			float inputReleaseTime;
			if (value is double num21)
			{
				inputReleaseTime = (float)num21;
			}
			else if (value is float num22)
			{
				inputReleaseTime = num22;
			}
			else if (value is int num23)
			{
				inputReleaseTime = num23;
			}
			else
			{
				inputReleaseTime = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			StateElapsedTime = inputReleaseTime;
			break;
		}
		case "PendingDirectionTime":
		{
			float inputReleaseTime;
			if (value is double num25)
			{
				inputReleaseTime = (float)num25;
			}
			else if (value is float num26)
			{
				inputReleaseTime = num26;
			}
			else if (value is int num27)
			{
				inputReleaseTime = num27;
			}
			else
			{
				inputReleaseTime = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			PendingDirectionTime = inputReleaseTime;
			break;
		}
		case "InputReleaseTime":
		{
			float inputReleaseTime;
			if (value is double num)
			{
				inputReleaseTime = (float)num;
			}
			else if (value is float num2)
			{
				inputReleaseTime = num2;
			}
			else if (value is int num3)
			{
				inputReleaseTime = num3;
			}
			else
			{
				inputReleaseTime = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			InputReleaseTime = inputReleaseTime;
			break;
		}
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("DivingCameraTargetUpPitch", DivingCameraTargetUpPitch);
		yield return ("DivingCameraTargetDownPitch", DivingCameraTargetDownPitch);
		yield return ("DivingCameraAngularSpeed", DivingCameraAngularSpeed);
		yield return ("DivingCameraAdjustDelayTime", DivingCameraAdjustDelayTime);
		yield return ("DivingCameraState", DivingCameraState);
		yield return ("InputDirection", InputDirection);
		yield return ("PendingInputDirection", PendingInputDirection);
		yield return ("LastAdjustDirection", LastAdjustDirection);
		yield return ("WaitingDirection", WaitingDirection);
		yield return ("StateElapsedTime", StateElapsedTime);
		yield return ("PendingDirectionTime", PendingDirectionTime);
		yield return ("InputReleaseTime", InputReleaseTime);
		yield return ("CameraRotationInGravity", CameraRotationInGravity);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
