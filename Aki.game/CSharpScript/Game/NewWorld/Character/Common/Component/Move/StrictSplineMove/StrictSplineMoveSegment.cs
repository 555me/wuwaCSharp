using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.StrictSplineMove;

internal sealed class StrictSplineMoveSegment
{
	internal required SplineCurve Curve;

	internal double StartDistance;

	internal double EndDistance;

	internal int Direction = 1;

	internal double StartSpeed;

	internal double EndSpeed;

	internal int PointIndex = -1;

	internal double Length => Math.Abs(EndDistance - StartDistance);

	internal double Duration => StrictSplineMoveUtils.GetDuration(Length, StartSpeed, EndSpeed);
}
