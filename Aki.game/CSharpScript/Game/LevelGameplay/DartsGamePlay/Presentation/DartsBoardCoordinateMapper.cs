using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public static class DartsBoardCoordinateMapper
{
	public const float DARTS_BOARD_MODEL_RADIUS_MM = 390f;

	public static DartsProjectileWorldTarget Map(DartsBoardLocal localMm, DartsBoardLayoutSnapshot layout)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		DartsBoardFrame boardFrame = layout.BoardFrame;
		float logicalBoardRadiusMm = layout.LogicalBoardRadiusMm;
		float modelOuterRadiusMm = layout.ModelOuterRadiusMm;
		if (!float.IsFinite(logicalBoardRadiusMm) || !float.IsFinite(modelOuterRadiusMm) || !float.IsFinite(layout.ModelDecorationOuterRadiusMm) || logicalBoardRadiusMm <= float.Epsilon || modelOuterRadiusMm <= float.Epsilon || layout.ModelDecorationOuterRadiusMm < modelOuterRadiusMm || boardFrame.ModelOuterRadiusWorld <= float.Epsilon)
		{
			return new DartsProjectileWorldTarget(boardFrame.Center, boardFrame.FrontNormal, outsideModel: true);
		}
		float num = boardFrame.ModelOuterRadiusWorld / logicalBoardRadiusMm;
		float xmm = localMm.Xmm;
		float ymm = localMm.Ymm;
		return new DartsProjectileWorldTarget(new FVector(boardFrame.Center.X + boardFrame.Right.X * xmm * num + boardFrame.Up.X * ymm * num, boardFrame.Center.Y + boardFrame.Right.Y * xmm * num + boardFrame.Up.Y * ymm * num, boardFrame.Center.Z + boardFrame.Right.Z * xmm * num + boardFrame.Up.Z * ymm * num), boardFrame.FrontNormal, IsOutsideModel(localMm, logicalBoardRadiusMm, modelOuterRadiusMm, layout.ModelDecorationOuterRadiusMm));
	}

	public static bool IsOutsideModel(DartsBoardLocal localMm, float logicalBoardRadiusMm, float modelOuterRadiusMm, float modelDecorationOuterRadiusMm)
	{
		if (!float.IsFinite(logicalBoardRadiusMm) || !float.IsFinite(modelOuterRadiusMm) || !float.IsFinite(modelDecorationOuterRadiusMm) || logicalBoardRadiusMm <= float.Epsilon || modelOuterRadiusMm <= float.Epsilon || modelDecorationOuterRadiusMm < modelOuterRadiusMm)
		{
			return true;
		}
		double num = (double)logicalBoardRadiusMm * (double)modelDecorationOuterRadiusMm / (double)modelOuterRadiusMm;
		double num2 = (double)localMm.Xmm * (double)localMm.Xmm + (double)localMm.Ymm * (double)localMm.Ymm;
		if (double.IsFinite(num2))
		{
			return num2 > num * num;
		}
		return true;
	}

	public static FVector ResolveCameraLocalSpawn(AActor cameraActor, in FVector cameraLocalOffsetCm)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = cameraActor.D_K2_GetActorLocation();
		FVector actorForwardVector = cameraActor.GetActorForwardVector();
		FVector actorRightVector = cameraActor.GetActorRightVector();
		FVector actorUpVector = cameraActor.GetActorUpVector();
		return new FVector((float)val.X + actorForwardVector.X * cameraLocalOffsetCm.X + actorRightVector.X * cameraLocalOffsetCm.Y + actorUpVector.X * cameraLocalOffsetCm.Z, (float)val.Y + actorForwardVector.Y * cameraLocalOffsetCm.X + actorRightVector.Y * cameraLocalOffsetCm.Y + actorUpVector.Y * cameraLocalOffsetCm.Z, (float)val.Z + actorForwardVector.Z * cameraLocalOffsetCm.X + actorRightVector.Z * cameraLocalOffsetCm.Y + actorUpVector.Z * cameraLocalOffsetCm.Z);
	}

	public static FVector ResolveCameraUp(AActor cameraActor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		FVector actorUpVector = cameraActor.GetActorUpVector();
		float num = MathF.Sqrt(actorUpVector.X * actorUpVector.X + actorUpVector.Y * actorUpVector.Y + actorUpVector.Z * actorUpVector.Z);
		if (num <= float.Epsilon)
		{
			return new FVector(0f, 0f, 1f);
		}
		return new FVector(actorUpVector.X / num, actorUpVector.Y / num, actorUpVector.Z / num);
	}
}
