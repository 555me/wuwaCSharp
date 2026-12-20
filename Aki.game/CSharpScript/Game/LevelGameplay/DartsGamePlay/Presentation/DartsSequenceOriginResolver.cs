using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public static class DartsSequenceOriginResolver
{
	public static FTransform ResolveTransform(DartsBoardFrame boardFrame, in FVector sequenceCenterOffset, float distanceFromMachineCm)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		FVector val = new FVector(boardFrame.MachineOrigin.X + boardFrame.FrontNormal.X * distanceFromMachineCm + sequenceCenterOffset.X, boardFrame.MachineOrigin.Y + boardFrame.FrontNormal.Y * distanceFromMachineCm + sequenceCenterOffset.Y, boardFrame.MachineOrigin.Z + boardFrame.FrontNormal.Z * distanceFromMachineCm + sequenceCenterOffset.Z);
		FVector val2 = new FVector(0f - boardFrame.FrontNormal.X, 0f - boardFrame.FrontNormal.Y, 0f - boardFrame.FrontNormal.Z);
		FVector up = boardFrame.Up;
		FRotator val3 = UKismetMathLibrary.MakeRotFromXZ(ref val2, ref up);
		return new FTransform(ref val3, ref val);
	}
}
