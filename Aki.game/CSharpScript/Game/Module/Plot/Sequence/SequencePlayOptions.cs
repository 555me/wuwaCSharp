namespace CSharpScript.Game.Module.Plot.Sequence;

public sealed class SequencePlayOptions
{
	public EPlotCameraMode? CameraMode { get; }

	public bool IsSubtitleUiUse { get; }

	public bool IsWaitRenderData { get; }

	public float PlayRate { get; }

	public bool IsControlEntity { get; }

	public bool HandlePlayer { get; }

	public bool UseSequenceCamera { get; }

	public bool FollowSequencePlayer { get; }

	public bool IsViewTargetControl
	{
		get
		{
			if (IsControlEntity)
			{
				return UseSequenceCamera;
			}
			return true;
		}
	}

	public bool DoNotHandlePlayerForControlEntityMode
	{
		get
		{
			if (IsControlEntity)
			{
				return !HandlePlayer;
			}
			return false;
		}
	}

	public SequencePlayOptions(EPlotCameraMode? cameraMode, EntityControlRuntimeOptions? entityControlOptions, bool isSubtitleUiUse, bool isWaitRenderData, float playRate)
	{
		CameraMode = cameraMode;
		IsSubtitleUiUse = isSubtitleUiUse;
		IsWaitRenderData = isWaitRenderData;
		PlayRate = playRate;
		IsControlEntity = entityControlOptions?.IsEnabled ?? false;
		HandlePlayer = entityControlOptions?.HandlePlayer ?? false;
		UseSequenceCamera = entityControlOptions?.UseSequenceCamera ?? false;
		FollowSequencePlayer = entityControlOptions?.FollowSequencePlayer ?? false;
	}
}
