using AkiClient.Game.Aki.Data.Gameplay.RhythmGame;

internal interface ICameraInterpolationState
{
	Vector StartPos { get; set; }

	Rotator StartRot { get; set; }

	float StartFov { get; set; }

	Vector TargetPos { get; set; }

	Rotator TargetRot { get; set; }

	float TargetFov { get; set; }

	Vector CurrentPos { get; set; }

	Rotator CurrentRot { get; set; }

	float CurrentFov { get; set; }

	bool IsInterpolating { get; set; }

	float InterpolationDuration { get; set; }

	float ElapsedTime { get; set; }

	RhythmGameSpeedLevelConfig? PrevConfig { get; set; }
}
