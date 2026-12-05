using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Gameplay.PilotThrow;
using UnrealEngine;

[Model(0)]
public class PilotThrowModel : ModelBase
{
	private int CurrentInteractHookPoint;

	private int TitanEntityId;

	private List<IPilotThrowTarget> PilotThrowTargets = new List<IPilotThrowTarget>();

	private BP_PilotThrowGameplaySetting_C? SettingDataAsset;

	public Vector? CurrentInRangePoint;

	public Vector LaunchDirection = Vector.Create(0.0, 0.0, 0.0);

	public float LaunchSpeed;

	public float LaunchGravity;

	public bool NeedMotorRide;

	public bool DisableInterrupt;

	public Vector? ForceLookDir;

	public Rotator CameraRot = Rotator.Create(0f, 0f, 0f);

	public Vector CameraLoc = Vector.Create(0.0, 0.0, 0.0);

	public Vector ProjectileSplineLastPoint = Vector.Create(0.0, 0.0, 0.0);

	private static PilotThrowModel? _Instance;

	public BP_PilotThrowGameplaySetting_C? Setting
	{
		get
		{
			if (SettingDataAsset == null)
			{
				Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowModel] SettingDataAsset is undefined", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return SettingDataAsset;
		}
	}

	public float AimPointInRangeDist
	{
		get
		{
			BP_PilotThrowGameplaySetting_C setting = Setting;
			return setting.目标点高亮距离 * setting.目标点高亮距离;
		}
	}

	public static PilotThrowModel Instance => _Instance;

	public void InitInteractInfo(int hookPointPbDataId, int titanEntityId, List<IPilotThrowTarget> pilotThrowTargets)
	{
		CurrentInteractHookPoint = hookPointPbDataId;
		TitanEntityId = titanEntityId;
		PilotThrowTargets = pilotThrowTargets;
	}

	public int GetCurrentInteractHookPoint()
	{
		return CurrentInteractHookPoint;
	}

	public int GetCurrentTitanEntityId()
	{
		return TitanEntityId;
	}

	public IReadOnlyList<IPilotThrowTarget> GetPilotThrowTargets()
	{
		return PilotThrowTargets;
	}

	public float GetSwitchAimTargetTime()
	{
		return ConfigCommonParamById.GetFloatConfig("PilotThrowSwitchTargetTime").Value;
	}

	public bool IsInProjectileSplineLastPointRange(Vector point)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		USplineComponent projectileSpline = PilotThrowController.Instance.ProjectileSpline;
		if (projectileSpline == null)
		{
			return false;
		}
		FVectorDouble val = point.ToUeVector(false);
		Vector val2 = Vector.Create((IVector)(object)projectileSpline.D_FindLocationClosestToWorldLocation(ref val, (ESplineCoordinateSpace)1));
		return Vector.DistSquared(point, val2) <= (double)AimPointInRangeDist;
	}

	protected override bool OnInit()
	{
		ResourceSystem.Instance.LoadTypeAsync("BP_PilotThrowGameplaySetting_C", (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<BP_PilotThrowGameplaySetting_C>("/Game/Aki/Data/Gameplay/PilotThrow/DA_PilotThrowSetting.DA_PilotThrowSetting", (Action<BP_PilotThrowGameplaySetting_C, string>)((BP_PilotThrowGameplaySetting_C? result, string _) =>
			{
				if (result == null)
				{
					Log.Instance.Error((ELogModule)309, (ELogAuthor)32, "[PilotThrowModel] Load DA_PilotThrowSetting Failed", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Data/Gameplay/PilotThrow/DA_PilotThrowSetting.DA_PilotThrowSetting")));
				}
				else
				{
					SettingDataAsset = result;
				}
			}), 100, "js_undefined");
		}), "js_undefined");
		return true;
	}

	public static PilotThrowModel GetOrCreateInstance()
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
		_Instance = new PilotThrowModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PilotThrowModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
