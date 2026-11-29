using System;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag;

public class ProjectedDragModeStrategy : BaseDragModeStrategy
{
	private readonly float ProjectionScreenSpaceSampleDistance = 20f;

	private readonly float ProjectionMinScreenTangentPixels = 0.1f;

	private readonly float ProjectionScreenSpaceDragScale = 1f;

	private readonly float ProjectionTangentAlignmentThreshold = 0.2f;

	private FVector2D ProjectionStartScreenPos2D = new FVector2D();

	private FVector2D ProjectionEndScreenPos2D = new FVector2D();

	private FVector2D ProjectionScreenDelta2D = new FVector2D();

	public override EKuroSplineConstrainedDragMode Mode { get; } = EKuroSplineConstrainedDragMode.Projected;

	public override void BeginDrag()
	{
		base.BeginDrag();
		Host?.SnapToSpline();
	}

	public override void SetCurrentScreenPosition(Vector screenPosition)
	{
	}

	public override void ApplyScreenDelta(Vector screenDelta)
	{
		IKuroSplineConstrainedDrag host = Host;
		if (host != null)
		{
			float currentDistanceAlongSpline = host.GetCurrentDistanceAlongSpline();
			float num = ComputeDistanceDeltaByProjectedTangent(screenDelta, currentDistanceAlongSpline);
			if (!MathUtils.Instance.IsNearlyZero((double)num, (double?)null))
			{
				host.SetDistanceAlongSpline(currentDistanceAlongSpline + num);
			}
		}
	}

	private float ComputeDistanceDeltaByProjectedTangent(Vector screenDelta, float anchorDistance)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController? characterController = Global.CharacterController;
		if (characterController == null || !((UnrealObject)characterController).IsValid())
		{
			return 0f;
		}
		IKuroSplineConstrainedDrag host = Host;
		if (host == null)
		{
			return 0f;
		}
		USplineComponent constraintSpline = host.GetConstraintSpline();
		if (constraintSpline == null || !((UnrealObject)constraintSpline).IsValid())
		{
			return 0f;
		}
		float splineLength = constraintSpline.GetSplineLength();
		float num = Math.Max(1f, ProjectionScreenSpaceSampleDistance);
		float num2 = MathUtils.Instance.Clamp(anchorDistance - num, 0f, splineLength);
		float num3 = MathUtils.Instance.Clamp(anchorDistance + num, 0f, splineLength);
		float num4 = num3 - num2;
		if (num4 < 0.0001f)
		{
			return 0f;
		}
		FVectorDouble val = constraintSpline.D_GetLocationAtDistanceAlongSpline(num2, (ESplineCoordinateSpace)1);
		FVectorDouble val2 = constraintSpline.D_GetLocationAtDistanceAlongSpline(num3, (ESplineCoordinateSpace)1);
		FVector2D projectionStartScreenPos2D = ProjectionStartScreenPos2D;
		FVector2D projectionEndScreenPos2D = ProjectionEndScreenPos2D;
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)Global.CharacterController, ref val, ref projectionStartScreenPos2D, false))
		{
			return 0f;
		}
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)Global.CharacterController, ref val2, ref projectionEndScreenPos2D, false))
		{
			return 0f;
		}
		ProjectionStartScreenPos2D = projectionStartScreenPos2D;
		ProjectionEndScreenPos2D = projectionEndScreenPos2D;
		FVector2D val3 = (ref ProjectionEndScreenPos2D) - (ref ProjectionStartScreenPos2D);
		float num5 = val3.Size();
		if (num5 < ProjectionMinScreenTangentPixels)
		{
			return 0f;
		}
		ProjectionScreenDelta2D.Set((float)screenDelta.X, (float)screenDelta.Y);
		float num6 = ProjectionScreenDelta2D.Size();
		if (num6 < 0.0001f)
		{
			return 0f;
		}
		FVector2D val4 = (ref val3) / num5;
		float num7 = FVector2D.DotProduct(ref ProjectionScreenDelta2D, ref val4);
		if (Math.Abs(num7) / num6 < ProjectionTangentAlignmentThreshold)
		{
			return 0f;
		}
		float num8 = num4 / num5;
		return num7 * num8 * ProjectionScreenSpaceDragScale;
	}

	public ProjectedDragModeStrategy()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
	}
}
