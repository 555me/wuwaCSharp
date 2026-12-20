using CSharpScript.Core.Common;
using UnrealEngine;

public static class WaterUtils
{
	public static bool TryGetWaterDepth(in FVectorDouble point, out float waterDepth)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		waterDepth = 0f;
		EKuroWaterVolumePolarity val = ResolveVolumePolarity(in point, out var distanceToUpper, out var _);
		if ((int)val == 1)
		{
			return false;
		}
		UNavigationSystemV1 navigationSystem = UNavigationSystemV1.GetNavigationSystem((UObject)(object)Info.Instance.World);
		float num = 0f;
		int num2;
		if (navigationSystem != null)
		{
			FVector val2 = FVectorDouble.op_Implicit(ref point);
			num2 = (navigationSystem.GetWaterDepthAtLocation(ref val2, ref waterDepth, ref num, 5000f) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		bool flag = (byte)num2 != 0;
		if ((int)val == 0 && (!flag || distanceToUpper > (double)waterDepth))
		{
			waterDepth = (float)distanceToUpper;
			flag = true;
		}
		return flag;
	}

	public static bool TryGetWaterBottomDeltaZ(in FVectorDouble point, float queryDownDistance, out double bottomDeltaZ)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		bottomDeltaZ = 0.0;
		EKuroWaterVolumePolarity val = ResolveVolumePolarity(in point, out var _, out var distanceToLower);
		if ((int)val == 1)
		{
			return false;
		}
		bool flag = (int)val == 0;
		double num = 0.0 - distanceToLower;
		UNavigationSystemV1 navigationSystem = UNavigationSystemV1.GetNavigationSystem((UObject)(object)Info.Instance.World);
		TArray<int> val2 = null;
		FVector val3 = new FVector();
		if (navigationSystem != null)
		{
			FVector val4 = FVectorDouble.op_Implicit(ref point);
			if (navigationSystem.GetWaterRegionInfoBelowLocation(ref val4, ref val2, ref val3, queryDownDistance))
			{
				bottomDeltaZ = (double)val3.Z - point.Z;
				if (flag && num < bottomDeltaZ)
				{
					bottomDeltaZ = num;
				}
				return true;
			}
		}
		if (flag)
		{
			bottomDeltaZ = num;
		}
		return flag;
	}

	public static bool TryGetWaterSurfaceAndBottomDeltaZ(in FVectorDouble point, out double surfaceDeltaZ, out double bottomDeltaZ, out bool inAirVolume)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		surfaceDeltaZ = 0.0;
		bottomDeltaZ = 0.0;
		EKuroWaterVolumePolarity val = ResolveVolumePolarity(in point, out var distanceToUpper, out var distanceToLower);
		inAirVolume = (int)val == 1;
		if (inAirVolume)
		{
			return false;
		}
		UNavigationSystemV1 navigationSystem = UNavigationSystemV1.GetNavigationSystem((UObject)(object)Info.Instance.World);
		float num = 0f;
		float num2 = 0f;
		int num3;
		if (navigationSystem != null)
		{
			FVector val2 = FVectorDouble.op_Implicit(ref point);
			num3 = (navigationSystem.GetWaterDepthAtLocation(ref val2, ref num, ref num2, 5000f) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		bool flag = (byte)num3 != 0;
		if (flag)
		{
			surfaceDeltaZ = num;
			bottomDeltaZ = num - num2;
		}
		if ((int)val == 0)
		{
			if (!flag || distanceToUpper > surfaceDeltaZ)
			{
				surfaceDeltaZ = distanceToUpper;
			}
			if (!flag)
			{
				bottomDeltaZ = 0.0 - distanceToLower;
				flag = true;
			}
		}
		return flag;
	}

	public static bool TryGetWaterVolumeSurfaceAndBottomDeltaZ(in FVectorDouble point, out double surfaceDeltaZ, out double bottomDeltaZ)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		surfaceDeltaZ = 0.0;
		bottomDeltaZ = 0.0;
		if ((int)ResolveVolumePolarity(in point, out var distanceToUpper, out var distanceToLower) != 0)
		{
			return false;
		}
		surfaceDeltaZ = distanceToUpper;
		bottomDeltaZ = 0.0 - distanceToLower;
		return true;
	}

	private static EKuroWaterVolumePolarity ResolveVolumePolarity(in FVectorDouble point, out double distanceToUpper, out double distanceToLower)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		distanceToUpper = 0.0;
		distanceToLower = 0.0;
		UKuroWaterDetectionSubsystem val = UKuroWaterDetectionSubsystem.Get((UObject)(object)Info.Instance.World);
		if (val != null)
		{
			return val.ResolvePointVolumePolarity(ref point, ref distanceToUpper, ref distanceToLower);
		}
		return (EKuroWaterVolumePolarity)2;
	}
}
