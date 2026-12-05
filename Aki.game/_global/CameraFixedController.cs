using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraFixedController : CameraControllerBase, ICanGetConfigMapValue
{
	private float FadeInTime;

	private float FadeOutTime;

	private TimerHandle? TickIdFadeIn;

	private TimerHandle? TickIdFadeOut;

	public bool IsLockedCamera;

	public bool IsChangingCamera;

	private ACameraActor? NowInCamera;

	private ACameraActor? LastInCamera;

	public CameraFixedController(FightCameraLogicComponent camera)
		: base(camera)
	{
	}

	public override string Name()
	{
		return "FixedController";
	}

	public void InitFixedCamera(Vector vectorLoc, Rotator vectorRot, float fov, float fadeInTime, float fadeOutTime)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (NowInCamera == null || !CheckIfTheSameCamera(vectorLoc) || (object)CameraModel.CurrentCameraActor != NowInCamera)
		{
			LastInCamera = NowInCamera;
			UWorld? world = GlobalData.World;
			TSubclassOf<AActor> val = TSubclassOf<AActor>.op_Implicit(ACameraActor.StaticClass());
			FRotator val2 = vectorRot.ToUeRotator();
			FVectorDouble val3 = vectorLoc.ToUeVector(false);
			FVectorDouble val4 = new FVectorDouble(1.0, 1.0, 1.0);
			FVector val5 = FVectorDouble.op_Implicit(ref val4);
			FTransformDouble val6 = new FTransformDouble(ref val2, ref val3, ref val5);
			AActor val7 = UKuroActorManager.D_SpawnActor((UObject)(object)world, val, ref val6, (ESpawnActorCollisionHandlingMethod)0, (AActor)null, (APawn)null, false);
			NowInCamera = (ACameraActor?)(object)((val7 is ACameraActor) ? val7 : null);
			if (NowInCamera != null)
			{
				FadeInTime = fadeInTime;
				FadeOutTime = fadeOutTime;
				NowInCamera.CameraComponent.FieldOfView = fov;
				NowInCamera.CameraComponent.bConstrainAspectRatio = false;
				AddEventSystem();
				FixedCameraSetViewTarget();
			}
		}
	}

	private void AddFadeIn()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		if (TickIdFadeIn != null && TimerSystem.Instance.Has(TickIdFadeIn))
		{
			TimerSystem.Instance.Remove(TickIdFadeIn);
			OnFadeIn(0f);
		}
		RemoveFadeOut();
		if ((double)FadeInTime > 0.2)
		{
			TickIdFadeIn = TimerSystem.Instance.Delay((TTimerAction)OnFadeIn, FadeInTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			OnFadeIn(0f);
		}
	}

	private void RemoveFadeIn()
	{
		if (TickIdFadeIn != null && TimerSystem.Instance.Has(TickIdFadeIn))
		{
			TimerSystem.Instance.Remove(TickIdFadeIn);
			OnFadeIn(0f);
		}
	}

	private void AddFadeOut()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		if (TickIdFadeOut != null && TimerSystem.Instance.Has(TickIdFadeOut))
		{
			TimerSystem.Instance.Remove(TickIdFadeOut);
			OnFadeOut(0f);
		}
		RemoveFadeIn();
		if ((double)FadeOutTime > 0.2)
		{
			TickIdFadeOut = TimerSystem.Instance.Delay((TTimerAction)OnFadeOut, FadeOutTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			OnFadeOut(0f);
		}
	}

	private void RemoveFadeOut()
	{
		if (TickIdFadeOut != null && TimerSystem.Instance.Has(TickIdFadeOut))
		{
			TimerSystem.Instance.Remove(TickIdFadeOut);
		}
	}

	private void OnFadeIn(float delta)
	{
		if (LastInCamera != NowInCamera)
		{
			ACameraActor? lastInCamera = LastInCamera;
			if (lastInCamera != null)
			{
				((AActor)lastInCamera).K2_DestroyActor();
			}
			LastInCamera = null;
		}
		IsChangingCamera = false;
	}

	private void OnFadeOut(float delta)
	{
		CameraModel.FightCamera.LogicComponent.CameraInputController.Unlock(this);
		ACameraActor? nowInCamera = NowInCamera;
		if (nowInCamera != null)
		{
			((AActor)nowInCamera).K2_DestroyActor();
		}
		NowInCamera = null;
		ACameraActor? lastInCamera = LastInCamera;
		if (lastInCamera != null)
		{
			((AActor)lastInCamera).K2_DestroyActor();
		}
		LastInCamera = null;
		RemoveEventSystem();
		RemoveFadeIn();
		RemoveFadeOut();
		IsChangingCamera = false;
	}

	private void FixedCameraSetViewTarget()
	{
		CameraController.Instance.SetViewTarget((AActor?)(object)NowInCamera, "FixedCameraSetViewTarget", FadeInTime, (EViewTargetBlendFunction)0, 0f, false, false, CameraModel.CameraName);
		CameraModel.FightCamera.LogicComponent.CameraInputController.Lock(this);
		CameraModel.FightCamera.LogicComponent.SetIsDitherEffectEnable(isEnable: false);
		IsLockedCamera = true;
		IsChangingCamera = true;
		AddFadeIn();
	}

	public bool FixedCameraResetViewTarget()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		if (LastInCamera != NowInCamera)
		{
			VirtualCamera desiredCamera = CameraModel.FightCamera.LogicComponent.DesiredCamera;
			Rotator armRotation = desiredCamera.ArmRotation;
			ACameraActor? nowInCamera = NowInCamera;
			Nullable val = ((nowInCamera != null) ? new Nullable(((AActor)nowInCamera).K2_GetActorRotation()) : ((Nullable)null));
			desiredCamera.ArmRotation = new Rotator(val.Value.Pitch, val.Value.Yaw, armRotation.Roll);
			CameraController.Instance.SetViewTarget((AActor?)(object)((Entity)CameraModel.FightCamera).GetComponent<FightCameraDisplayComponent>()?.CameraActor, "FixedCameraResetViewTarget", FadeOutTime, (EViewTargetBlendFunction)0, 0f, false, false, CameraModel.CameraName);
			CameraModel.FightCamera.LogicComponent.CameraInputController.Lock(this);
			IsChangingCamera = true;
			AddFadeOut();
			return true;
		}
		return false;
	}

	private void AddEventSystem()
	{
		if (!EventSystem.Instance.Has<float, string>(EEventName.CameraViewTargetChanged, OnViewTargetChanged))
		{
			EventSystem.Instance.Add<float, string>(EEventName.CameraViewTargetChanged, OnViewTargetChanged);
		}
		if (!EventSystem.Instance.Has(EEventName.FixedCameraRestored, OnFixedCameraRestored))
		{
			EventSystem.Instance.Add(EEventName.FixedCameraRestored, (Action)OnFixedCameraRestored);
		}
	}

	private void RemoveEventSystem()
	{
		if (EventSystem.Instance.Has<float, string>(EEventName.CameraViewTargetChanged, OnViewTargetChanged))
		{
			EventSystem.Instance.Remove<float, string>(EEventName.CameraViewTargetChanged, OnViewTargetChanged);
		}
		if (EventSystem.Instance.Has(EEventName.FixedCameraRestored, OnFixedCameraRestored))
		{
			EventSystem.Instance.Remove(EEventName.FixedCameraRestored, (Action)OnFixedCameraRestored);
		}
	}

	protected void OnViewTargetChanged(float f, string cameraName)
	{
		if (!(cameraName != CameraModel?.CameraName) && NowInCamera != null && (object)CameraModel.CurrentCameraActor != NowInCamera && IsLockedCamera)
		{
			CameraModel.FightCamera.LogicComponent.CameraInputController.Unlock(this);
			RemoveEventSystem();
			IsLockedCamera = false;
		}
	}

	protected void OnFixedCameraRestored()
	{
		if (IsLockedCamera)
		{
			FixedCameraResetViewTarget();
		}
		CameraModel.FightCamera.LogicComponent.SetIsDitherEffectEnable(isEnable: true);
	}

	private bool CheckIfTheSameCamera(Vector vectorLoc)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		ACameraActor? nowInCamera = NowInCamera;
		Nullable val = ((nowInCamera != null) ? new Nullable(((AActor)nowInCamera).D_K2_GetActorLocation()) : ((Nullable)null));
		if (MathUtils.Instance.IsNearlyEqual(val.Value.X, vectorLoc.ToUeVector(false).X, (double?)0.0001) && MathUtils.Instance.IsNearlyEqual(val.Value.Y, vectorLoc.ToUeVector(false).Y, (double?)0.0001) && MathUtils.Instance.IsNearlyEqual(val.Value.Z, vectorLoc.ToUeVector(false).Z, (double?)0.0001))
		{
			return true;
		}
		return false;
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "FadeInTime":
			value = FadeInTime;
			return true;
		case "FadeOutTime":
			value = FadeOutTime;
			return true;
		case "TickIdFadeIn":
			value = TickIdFadeIn;
			return true;
		case "TickIdFadeOut":
			value = TickIdFadeOut;
			return true;
		case "IsLockedCamera":
			value = IsLockedCamera;
			return true;
		case "IsChangingCamera":
			value = IsChangingCamera;
			return true;
		case "NowInCamera":
			value = NowInCamera;
			return true;
		case "LastInCamera":
			value = LastInCamera;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected Obj, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected Obj, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected Obj, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		switch (key)
		{
		case "FadeInTime":
		{
			float fadeOutTime;
			if (value is double num5)
			{
				fadeOutTime = (float)num5;
			}
			else if (value is float num6)
			{
				fadeOutTime = num6;
			}
			else if (value is int num7)
			{
				fadeOutTime = num7;
			}
			else
			{
				fadeOutTime = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			FadeInTime = fadeOutTime;
			break;
		}
		case "FadeOutTime":
		{
			float fadeOutTime;
			if (value is double num)
			{
				fadeOutTime = (float)num;
			}
			else if (value is float num2)
			{
				fadeOutTime = num2;
			}
			else if (value is int num3)
			{
				fadeOutTime = num3;
			}
			else
			{
				fadeOutTime = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			FadeOutTime = fadeOutTime;
			break;
		}
		case "TickIdFadeIn":
			TickIdFadeIn = (TimerHandle)value;
			break;
		case "TickIdFadeOut":
			TickIdFadeOut = (TimerHandle)value;
			break;
		case "IsLockedCamera":
			IsLockedCamera = (bool)value;
			break;
		case "IsChangingCamera":
			IsChangingCamera = (bool)value;
			break;
		case "NowInCamera":
			NowInCamera = (ACameraActor)value;
			break;
		case "LastInCamera":
			LastInCamera = (ACameraActor)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("FadeInTime", FadeInTime);
		yield return ("FadeOutTime", FadeOutTime);
		yield return ("TickIdFadeIn", TickIdFadeIn);
		yield return ("TickIdFadeOut", TickIdFadeOut);
		yield return ("IsLockedCamera", IsLockedCamera);
		yield return ("IsChangingCamera", IsChangingCamera);
		yield return ("NowInCamera", NowInCamera);
		yield return ("LastInCamera", LastInCamera);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
