public interface IRollDiceParam
{
	float? AniProcess { get; set; }

	int? AniNum { get; set; }

	int[] DicePoints { get; set; }

	bool? IsNormalTimer { get; set; }

	ERollDiceCameraMode? CameraMode { get; set; }

	string? BpDiceCase { get; set; }

	string? DiceCameraCase { get; set; }
}
