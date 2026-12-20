using System;
using CSharpScript.Game;
using UnrealEngine;

public static class ScreenUtils
{
	public static bool ProjectActorCapsuleToScreenRect(BaseActorComponent actorComp, out double minX, out double minY, out double maxX, out double maxY)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		minX = double.MaxValue;
		minY = double.MaxValue;
		maxX = double.MinValue;
		maxY = double.MinValue;
		APlayerController playerController = Global.PlayerController;
		if (playerController == null)
		{
			return false;
		}
		FVectorDouble actorLocation = actorComp.ActorLocation;
		FQuat actorQuat = actorComp.ActorQuat;
		FVectorDouble val = new FVectorDouble((double)actorComp.ScaledRadius, (double)actorComp.ScaledRadius, (double)actorComp.ScaledHalfHeight);
		for (int i = 0; i < 8; i++)
		{
			FVectorDouble val2 = new FVectorDouble((double)(((i & 1) != 0) ? 1 : (-1)), (double)(((i & 2) != 0) ? 1 : (-1)), (double)(((i & 4) != 0) ? 1 : (-1)));
			FVectorDouble val3 = (ref val) * (ref val2);
			FVectorDouble val4 = actorQuat.RotateVectorDouble(ref val3);
			FVectorDouble val5 = (ref actorLocation) + (ref val4);
			FVector2D val6 = default;
			if (!UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val5, ref val6, false))
			{
				return false;
			}
			minX = Math.Min(minX, val6.X);
			minY = Math.Min(minY, val6.Y);
			maxX = Math.Max(maxX, val6.X);
			maxY = Math.Max(maxY, val6.Y);
		}
		return true;
	}
}
