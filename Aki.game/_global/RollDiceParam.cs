using System;

public class RollDiceParam : IRollDiceParam
{
	public float? AniProcess { get; set; }

	public int? AniNum { get; set; }

	public int[] DicePoints { get; set; } = Array.Empty<int>();

	public bool? IsNormalTimer { get; set; }

	public ERollDiceCameraMode? CameraMode { get; set; }

	public string? BpDiceCase { get; set; }

	public string? DiceCameraCase { get; set; }
}
