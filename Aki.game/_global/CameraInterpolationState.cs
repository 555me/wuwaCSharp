using AkiClient.Game.Aki.Data.Gameplay.RhythmGame;

internal class CameraInterpolationState : ICameraInterpolationState
{
	public Vector StartPos { get; set; } = Vector.Create();

	public Rotator StartRot { get; set; } = Rotator.Create();

	public float StartFov { get; set; }

	public Vector TargetPos { get; set; } = Vector.Create();

	public Rotator TargetRot { get; set; } = Rotator.Create();

	public float TargetFov { get; set; }

	public Vector CurrentPos { get; set; } = Vector.Create();

	public Rotator CurrentRot { get; set; } = Rotator.Create();

	public float CurrentFov { get; set; }

	public bool IsInterpolating { get; set; }

	public float InterpolationDuration { get; set; }

	public float ElapsedTime { get; set; }

	public RhythmGameSpeedLevelConfig? PrevConfig { get; set; }
}
