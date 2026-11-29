using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.NPC.Tuanzi.CommonConfig;
using CSharpScript.Game.Camera;
using UnrealEngine;

[Controller(0)]
public class DangoGlobalController : ControllerBase
{
	private static DangoGlobalController? _Instance;

	public static DangoGlobalController Instance => _Instance;

	public void InitGlobalConfig(string configPath, Action<bool>? callback = null)
	{
		ResourceSystem.Instance.LoadAsync<BP_DangoGlobalConfig_C>(configPath, (Action<BP_DangoGlobalConfig_C, string>)((BP_DangoGlobalConfig_C? result, string _) =>
		{
			if (result == null || !((UnrealObject)result).IsValid())
			{
				callback?.Invoke(obj: false);
			}
			else
			{
				DangoGlobalConfig config = DangoGlobalConfig.Create(result);
				DangoGlobalModel.Instance.Config = config;
				callback?.Invoke(obj: true);
			}
		}), (EResourceLoadPriority)100, "Ui.DangoUi");
	}

	public void ApplyDangoMoveCamera(Vector lookAtPosition)
	{
		DangoGlobalConfig config = DangoGlobalModel.Instance.Config;
		if (CameraModel.Instance.MainModel.CameraMode == ECustomCameraMode.Free && config != null)
		{
			CameraController.Instance.MainModel.FreeCamera.LogicComponent.ApplyCameraBlend(lookAtPosition, null, config.MovingCameraArmLength, config.MovingCameraBlendTime, config.MovingCameraCurve, config.MovingCameraFov);
		}
	}

	public void ApplyDangoBeforeMoveCamera(Vector lookAtPosition, Action? callback = null)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		DangoGlobalConfig config = DangoGlobalModel.Instance.Config;
		bool flag = CameraModel.Instance.MainModel.CameraMode == ECustomCameraMode.Free;
		ACameraActor cameraActor = CameraController.Instance.MainModel.FreeCamera.DisplayComponent.CameraActor;
		if (config == null || !flag || cameraActor == null || !((UnrealObject)cameraActor).IsValid())
		{
			callback?.Invoke();
			return;
		}
		int beforeMoveCameraArmLength = config.BeforeMoveCameraArmLength;
		Quat val = Quat.Create(0.0, 0.0, 0.0, 1.0);
		Vector val2 = Vector.Create();
		Vector val3 = Vector.Create();
		val.FromUeQuat(((AActor)cameraActor).K2_GetActorQuaternion());
		val.RotateVector(Vector.ForwardVectorProxy, val3);
		val3.MultiplyEqual((double)(-beforeMoveCameraArmLength));
		val3.AdditionEqual(lookAtPosition);
		FVectorDouble val4 = ((AActor)cameraActor).D_K2_GetActorLocation();
		val2.FromUeVector(ref val4);
		double num = Vector.Dist(val3, val2);
		if (num < (double)config.BeforeMoveCameraTriggerDistance)
		{
			callback?.Invoke();
			return;
		}
		float num2 = 0f;
		num2 = ((!(num > (double)config.BeforeMoveCameraFarDistance)) ? ((float)MathUtils.Instance.RangeClamp(num, (double)config.BeforeMoveCameraCloseDistanceEdgeMin, (double)config.BeforeMoveCameraCloseDistanceEdgeMax, (double)config.BeforeMoveCameraBlendTimeCloseMin, (double)config.BeforeMoveCameraBlendTimeCloseMax)) : config.BeforeMoveCameraBlendTimeFar);
		CameraController.Instance.MainModel.FreeCamera.LogicComponent.ApplyCameraBlend(lookAtPosition, null, beforeMoveCameraArmLength, num2, config.BeforeMoveCameraCurve, config.BeforeMoveCameraFov, callback);
	}

	public static DangoGlobalController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new DangoGlobalController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DangoGlobalController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
