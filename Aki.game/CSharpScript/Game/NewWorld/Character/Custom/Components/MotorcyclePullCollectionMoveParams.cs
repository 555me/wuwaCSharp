namespace CSharpScript.Game.NewWorld.Character.Custom.Components;

public readonly record struct MotorcyclePullCollectionMoveParams
{
	public static MotorcyclePullCollectionMoveParams Default => new MotorcyclePullCollectionMoveParams
	{
		CaptureDistance = 150f,
		CaptureDistanceLimit = 10000f,
		MoveSpeed = 4000f,
		MoveAcceleration = 500f,
		MoveMaxSpeed = 6000f,
		NoProgressMoveDuration = 500f
	};

	public float CaptureDistance { get; init; }

	public float CaptureDistanceLimit { get; init; }

	public float MoveSpeed { get; init; }

	public float MoveAcceleration { get; init; }

	public float MoveMaxSpeed { get; init; }

	public float NoProgressMoveDuration { get; init; }
}
