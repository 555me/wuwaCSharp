using UnrealEngine;

public class VoxelUtils
{
	public static FKuroVoxelInfo GetVoxelInfo(UWorld world, FVectorDouble location, ref int errorCode, float searchStep = -1f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return UKuroVoxelSystem.D_GetVoxelInfoAtPos(world, location, ref errorCode, (double)searchStep);
	}

	public static bool TryGetVoxelInfo(UWorld world, FVectorDouble location, ref FKuroVoxelInfo outVoxelInfo, ref int errorCode, float searchStep = -1f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (!UKuroVoxelSystem.D_TryGetVoxelInfoAtPos(world, location, ref outVoxelInfo, ref errorCode, (double)searchStep) && errorCode == 0)
		{
			return true;
		}
		return false;
	}
}
