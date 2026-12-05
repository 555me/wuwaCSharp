internal class FreeCameraState : IFreeCameraState
{
	public IFreeCameraConfig Config { get; set; }

	public float Timer { get; set; }

	public int LastDirection { get; set; }

	public bool IsInterpolating { get; set; }

	public float InterpolationElapsedTime { get; set; }

	public int StartDirection { get; set; }

	public int TargetDirection { get; set; }

	public bool? IsExiting { get; set; }

	public Vector? ExitRelativePos { get; set; }

	public Rotator? ExitRelativeRot { get; set; }

	public int? ExitFollowConfigIndex { get; set; }
}
