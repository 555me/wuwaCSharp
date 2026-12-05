using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Reward;

[Model(0)]
public class RewardModel : ModelBase
{
	private const string CHECK_GROUND_PROFILE_KEY = "RewardModel_CheckGroundHit";

	private const string CHECK_WATER_PROFILE_KEY = "RewardModel_CheckWaterHit";

	private UTraceSphereElement? GroundTrace;

	private UTraceLineElement? WaterTrace;

	private static RewardModel? _Instance;

	public static RewardModel Instance => _Instance;

	private void InitTraceInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		GroundTrace = new UTraceSphereElement();
		((UTraceBaseElement)GroundTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)GroundTrace).bIsSingle = true;
		((UTraceBaseElement)GroundTrace).bIgnoreSelf = true;
		((UTraceBaseElement)GroundTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		WaterTrace = new UTraceLineElement();
		((UTraceBaseElement)WaterTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)WaterTrace).bIsSingle = true;
		((UTraceBaseElement)WaterTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
	}

	public bool CheckGroundHit(IVector centerLocation, float radius, float zOffset)
	{
		if (GroundTrace == null)
		{
			InitTraceInfo();
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)GroundTrace, centerLocation);
		((UTraceBaseElement)GroundTrace).SetEndLocation(((IVector2D)centerLocation).X, ((IVector2D)centerLocation).Y, centerLocation.Z + (double)zOffset);
		GroundTrace.Radius = radius;
		bool result = false;
		if (TraceElementCommon.Instance.SphereTrace(GroundTrace, "RewardModel_CheckGroundHit") && ((UTraceBaseElement)GroundTrace).HitResult.bBlockingHit)
		{
			result = true;
		}
		return result;
	}

	public bool CheckWaterHit(IVector preFrameLocation, IVector centerLocation, float zOffset, float radius)
	{
		if (WaterTrace == null)
		{
			InitTraceInfo();
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterTrace, preFrameLocation);
		((UTraceBaseElement)WaterTrace).SetEndLocation(((IVector2D)centerLocation).X, ((IVector2D)centerLocation).Y, centerLocation.Z - (double)zOffset);
		bool result = false;
		if (TraceElementCommon.Instance.LineTrace(WaterTrace, "RewardModel_CheckWaterHit") && ((UTraceBaseElement)WaterTrace).HitResult.bBlockingHit)
		{
			result = true;
		}
		return result;
	}

	public static RewardModel GetOrCreateInstance()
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
		_Instance = new RewardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RewardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
