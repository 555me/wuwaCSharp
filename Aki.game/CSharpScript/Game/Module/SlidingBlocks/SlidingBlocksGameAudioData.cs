using AkiClient.Game.Aki.Data.Gameplay.Tetris;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksGameAudioData
{
	public string? GameSpeedUpAudio;

	public string? TetrominoStartFallAudio;

	public string? SuccessAudio;

	public string? FailAudio;

	public string? RestartAudio;

	public string? RotateAudio;

	public string? AimingMoveAudio;

	public void Init()
	{
		Bp_Tetris_C setting = SlidingBlocksGlobal.Setting;
		GameSpeedUpAudio = AudioSystem.Instance.parseAudioEventPath(setting.AudioGameSpeedUp);
		TetrominoStartFallAudio = AudioSystem.Instance.parseAudioEventPath(setting.AudioTetrominoStartFall);
		SuccessAudio = AudioSystem.Instance.parseAudioEventPath(setting.AudioGameSuccess);
		FailAudio = AudioSystem.Instance.parseAudioEventPath(setting.AudioGameFail);
		RestartAudio = AudioSystem.Instance.parseAudioEventPath(setting.AudioGameRestart);
		RotateAudio = AudioSystem.Instance.parseAudioEventPath(setting.AudioTetrominoRotate);
		AimingMoveAudio = AudioSystem.Instance.parseAudioEventPath(setting.AudioAimingMove);
	}

	public void Reset()
	{
		GameSpeedUpAudio = null;
		TetrominoStartFallAudio = null;
		SuccessAudio = null;
		FailAudio = null;
		RestartAudio = null;
		RotateAudio = null;
		AimingMoveAudio = null;
	}
}
