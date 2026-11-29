using System;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class AiRacingPerceptionData
{
	public Vector PlayerLocation = Vector.Create();

	public Vector SelfLocation = Vector.Create();

	public float DistanceBetween;

	public Nullable SelfSplineMoveData;

	public Vector PlayerVelocity = Vector.Create();

	public float PlayerAbsSpeed;

	public Vector SelfEstimationVelocity = Vector.Create();

	public float SelfAbsSpeed;

	public float DeltaAbsSpeed;

	public float SelfKeepMovingTime;
}
