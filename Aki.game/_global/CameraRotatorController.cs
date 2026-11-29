using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraRotatorController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	public readonly Rotator StartRotator = Rotator.Create();

	public readonly Rotator DesRotator = Rotator.Create();

	public readonly Rotator CurrentRotator = Rotator.Create();

	private bool IsActive;

	private float Time;

	private float StayTime;

	private float CurrentTime;

	public float Alpha;

	private float MinAlpha;

	private float MaxAlpha;

	private CurveBase? RotatorAlphaCurve;

	private bool CanBreakByInput = true;

	private Vector SustainingLookAt = Vector.Create();

	private Vector SustainingTemp = Vector.Create();

	private bool IsSustainingMode;

	private Action? FinishCallback;

	public override string Name()
	{
		return "RotatorController";
	}

	public void PlayCameraRotator(Vector lookAt1, Vector lookAt2, Rotator addRotator, float time, bool canBreakByInput = true, float stayTime = 0f)
	{
		BeginCameraRotator(lookAt1, lookAt2, addRotator, time, stayTime, 0f, 1f, canBreakByInput);
	}

	public void PlayCameraRotatorWithCurve(Vector lookAt1, Vector lookAt2, Rotator addRotator, float time, float minAlpha, float maxAlpha, CurveBase curve, bool canBreakByInput = true, float stayTime = 0f, Action? callback = null)
	{
		RotatorAlphaCurve = curve;
		BeginCameraRotator(lookAt1, lookAt2, addRotator, time, stayTime, minAlpha, maxAlpha, canBreakByInput, callback);
	}

	public void PlayCameraEulerRotator(Rotator desRotator, float time, bool canBreakByInput = true, float stayTime = 0f)
	{
		BeginCameraEulerRotator(desRotator, time, stayTime, 0f, 1f, canBreakByInput);
	}

	public void PlayCameraEulerRotatorWithCurve(Rotator desRotator, float time, float minAlpha, float maxAlpha, CurveBase curve, bool canBreakByInput = true, float stayTime = 0f)
	{
		RotatorAlphaCurve = curve;
		BeginCameraEulerRotator(desRotator, time, stayTime, minAlpha, maxAlpha, canBreakByInput);
	}

	private void UpdateArmRotationModifier(float deltaTime)
	{
		if (!IsActive)
		{
			return;
		}
		var (value, value2) = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterInputComponent>().GetCameraInput();
		if (CanBreakByInput && (Math.Abs(value) > 0f || Math.Abs(value2) > 0f))
		{
			FinishCameraRotator();
			return;
		}
		float num = CurrentTime / Time;
		if (RotatorAlphaCurve != null)
		{
			Alpha = RotatorAlphaCurve.GetCurrentValue(num);
		}
		else
		{
			Alpha = num;
		}
		Alpha = MathUtils.Instance.Clamp(Alpha, MinAlpha, MaxAlpha);
		if (IsSustainingMode)
		{
			SustainingLookAt.Subtraction(Camera.PlayerLocation, SustainingTemp);
			SustainingTemp.Rotation((IRotator)(object)DesRotator);
			if (!Camera.IsInNormalGravityMode())
			{
				CameraUtility.GetRotatorInGravity(DesRotator, DesRotator);
			}
		}
		Rotator.Lerp(StartRotator, DesRotator, Alpha, CurrentRotator);
		if (Camera.IsInNormalGravityMode())
		{
			Camera.DesiredCamera.ArmRotation = Rotator.Create((IRotator)(object)CurrentRotator);
		}
		else
		{
			CameraUtility.SetRotatorInGravity(Camera.DesiredCamera.ArmRotation, CurrentRotator);
		}
		if (CurrentTime >= Time + StayTime)
		{
			FinishCameraRotator();
		}
		CurrentTime += deltaTime;
	}

	private void BeginCameraRotator(Vector lookAt1, Vector lookAt2, Rotator addRotator, float time, float stayTime, float minAlpha, float maxAlpha, bool canBreakByInput, Action? finishCallback = null)
	{
		IsActive = true;
		if (Camera.IsInNormalGravityMode())
		{
			StartRotator.FromUeRotator(Camera.CurrentCamera.ArmRotation);
		}
		else
		{
			CameraUtility.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, StartRotator);
		}
		Vector val = Vector.Create();
		lookAt2.Subtraction(lookAt1, val);
		val.Rotation((IRotator)(object)DesRotator);
		if (!Camera.IsInNormalGravityMode())
		{
			CameraUtility.GetRotatorInGravity(DesRotator, DesRotator);
		}
		Time = time;
		StayTime = stayTime;
		CurrentTime = 0f;
		Alpha = 0f;
		MinAlpha = minAlpha;
		MaxAlpha = maxAlpha;
		CanBreakByInput = canBreakByInput;
		FinishCallback = finishCallback;
		MathUtils.Instance.ComposeRotator(DesRotator, addRotator, (object)DesRotator);
		UpdateCameraInputState();
	}

	public void BeginCameraSustainingRotator(Vector lookAtPosition, float time, float stayTime, int minAlpha, int maxAlpha, bool canBreakByInput, Action? callback = null)
	{
		IsActive = true;
		IsSustainingMode = true;
		if (Camera.IsInNormalGravityMode())
		{
			StartRotator.FromUeRotator(Camera.CurrentCamera.ArmRotation);
		}
		else
		{
			CameraUtility.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, StartRotator);
		}
		SustainingLookAt.DeepCopy(lookAtPosition);
		Time = time;
		StayTime = stayTime;
		CurrentTime = 0f;
		Alpha = 0f;
		MinAlpha = minAlpha;
		MaxAlpha = maxAlpha;
		CanBreakByInput = canBreakByInput;
		FinishCallback = callback;
		UpdateCameraInputState();
	}

	private void BeginCameraEulerRotator(Rotator desRotator, float time, float stayTime, float minAlpha, float maxAlpha, bool canBreakByInput)
	{
		IsActive = true;
		if (Camera.IsInNormalGravityMode())
		{
			StartRotator.FromUeRotator(Camera.CurrentCamera.ArmRotation);
			DesRotator.Set(desRotator.Pitch, desRotator.Yaw, desRotator.Roll);
		}
		else
		{
			CameraUtility.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, StartRotator);
			CameraUtility.GetRotatorInGravity(desRotator, DesRotator);
		}
		Time = time;
		StayTime = stayTime;
		CurrentTime = 0f;
		Alpha = 0f;
		MinAlpha = minAlpha;
		MaxAlpha = maxAlpha;
		CanBreakByInput = canBreakByInput;
		UpdateCameraInputState();
	}

	private void FinishCameraRotator()
	{
		IsActive = false;
		IsSustainingMode = false;
		RotatorAlphaCurve = null;
		Camera.CameraInputController.Unlock(this);
		Camera.CameraRotationZone.Unlock(this);
		FinishCallback?.Invoke();
		FinishCallback = null;
	}

	private void UpdateCameraInputState()
	{
		if (CanBreakByInput)
		{
			Camera.CameraInputController.Unlock(this);
		}
		else
		{
			Camera.CameraInputController.Lock(this);
		}
		Camera.CameraRotationZone.Lock(this);
	}

	protected override void UpdateInternal(float deltaTime)
	{
		UpdateArmRotationModifier(deltaTime);
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "StartRotator":
			value = StartRotator;
			return true;
		case "DesRotator":
			value = DesRotator;
			return true;
		case "CurrentRotator":
			value = CurrentRotator;
			return true;
		case "IsActive":
			value = IsActive;
			return true;
		case "Time":
			value = Time;
			return true;
		case "StayTime":
			value = StayTime;
			return true;
		case "CurrentTime":
			value = CurrentTime;
			return true;
		case "Alpha":
			value = Alpha;
			return true;
		case "MinAlpha":
			value = MinAlpha;
			return true;
		case "MaxAlpha":
			value = MaxAlpha;
			return true;
		case "RotatorAlphaCurve":
			value = RotatorAlphaCurve;
			return true;
		case "CanBreakByInput":
			value = CanBreakByInput;
			return true;
		case "SustainingLookAt":
			value = SustainingLookAt;
			return true;
		case "SustainingTemp":
			value = SustainingTemp;
			return true;
		case "IsSustainingMode":
			value = IsSustainingMode;
			return true;
		case "FinishCallback":
			value = FinishCallback;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Expected Obj, but got Unknown
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Expected Obj, but got Unknown
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Expected Obj, but got Unknown
		switch (key)
		{
		case "IsActive":
			IsActive = (bool)value;
			break;
		case "Time":
		{
			float maxAlpha;
			if (value is double num9)
			{
				maxAlpha = (float)num9;
			}
			else if (value is float num10)
			{
				maxAlpha = num10;
			}
			else if (value is int num11)
			{
				maxAlpha = num11;
			}
			else
			{
				maxAlpha = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			Time = maxAlpha;
			break;
		}
		case "StayTime":
		{
			float maxAlpha;
			if (value is double num21)
			{
				maxAlpha = (float)num21;
			}
			else if (value is float num22)
			{
				maxAlpha = num22;
			}
			else if (value is int num23)
			{
				maxAlpha = num23;
			}
			else
			{
				maxAlpha = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			StayTime = maxAlpha;
			break;
		}
		case "CurrentTime":
		{
			float maxAlpha;
			if (value is double num5)
			{
				maxAlpha = (float)num5;
			}
			else if (value is float num6)
			{
				maxAlpha = num6;
			}
			else if (value is int num7)
			{
				maxAlpha = num7;
			}
			else
			{
				maxAlpha = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			CurrentTime = maxAlpha;
			break;
		}
		case "Alpha":
		{
			float maxAlpha;
			if (value is double num17)
			{
				maxAlpha = (float)num17;
			}
			else if (value is float num18)
			{
				maxAlpha = num18;
			}
			else if (value is int num19)
			{
				maxAlpha = num19;
			}
			else
			{
				maxAlpha = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			Alpha = maxAlpha;
			break;
		}
		case "MinAlpha":
		{
			float maxAlpha;
			if (value is double num13)
			{
				maxAlpha = (float)num13;
			}
			else if (value is float num14)
			{
				maxAlpha = num14;
			}
			else if (value is int num15)
			{
				maxAlpha = num15;
			}
			else
			{
				maxAlpha = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			MinAlpha = maxAlpha;
			break;
		}
		case "MaxAlpha":
		{
			float maxAlpha;
			if (value is double num)
			{
				maxAlpha = (float)num;
			}
			else if (value is float num2)
			{
				maxAlpha = num2;
			}
			else if (value is int num3)
			{
				maxAlpha = num3;
			}
			else
			{
				maxAlpha = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			MaxAlpha = maxAlpha;
			break;
		}
		case "RotatorAlphaCurve":
			RotatorAlphaCurve = (CurveBase)value;
			break;
		case "CanBreakByInput":
			CanBreakByInput = (bool)value;
			break;
		case "SustainingLookAt":
			SustainingLookAt = (Vector)value;
			break;
		case "SustainingTemp":
			SustainingTemp = (Vector)value;
			break;
		case "IsSustainingMode":
			IsSustainingMode = (bool)value;
			break;
		case "FinishCallback":
			FinishCallback = (Action)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("StartRotator", StartRotator);
		yield return ("DesRotator", DesRotator);
		yield return ("CurrentRotator", CurrentRotator);
		yield return ("IsActive", IsActive);
		yield return ("Time", Time);
		yield return ("StayTime", StayTime);
		yield return ("CurrentTime", CurrentTime);
		yield return ("Alpha", Alpha);
		yield return ("MinAlpha", MinAlpha);
		yield return ("MaxAlpha", MaxAlpha);
		yield return ("RotatorAlphaCurve", RotatorAlphaCurve);
		yield return ("CanBreakByInput", CanBreakByInput);
		yield return ("SustainingLookAt", SustainingLookAt);
		yield return ("SustainingTemp", SustainingTemp);
		yield return ("IsSustainingMode", IsSustainingMode);
		yield return ("FinishCallback", FinishCallback);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
