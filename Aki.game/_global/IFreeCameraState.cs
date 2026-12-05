internal interface IFreeCameraState
{
	IFreeCameraConfig Config { get; set; }

	float Timer { get; set; }

	int LastDirection { get; set; }

	bool IsInterpolating { get; set; }

	float InterpolationElapsedTime { get; set; }

	int StartDirection { get; set; }

	int TargetDirection { get; set; }

	bool? IsExiting { get; set; }

	Vector? ExitRelativePos { get; set; }

	Rotator? ExitRelativeRot { get; set; }

	int? ExitFollowConfigIndex { get; set; }
}
