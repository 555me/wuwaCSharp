using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.RefCompController;

public class SequenceDriveHelper
{
	public const float SEQUENCE_TIME_EPSILON = 0.001f;

	public const float MIN_STEP_FRAME_RATIO = 0.5f;

	public const float MAX_STEP_FRAME_RATIO = 3f;

	public const int DEFAULT_NOMINAL_FRAME_RATE = 60;

	public const float DEFAULT_NOMINAL_FRAME_SECONDS = 1f / 60f;

	public static float GetNominalFrameSeconds()
	{
		float frameSeconds = GameSettingsDeviceRender.Instance.FrameSeconds;
		if (!float.IsFinite(frameSeconds) || !(frameSeconds > 0f))
		{
			return 1f / 60f;
		}
		return frameSeconds;
	}

	public static ClampStepResult ClampStep(float advance, float accumulated, float remaining)
	{
		float nominalFrameSeconds = GetNominalFrameSeconds();
		float num = nominalFrameSeconds * 0.5f;
		float num2 = nominalFrameSeconds * 3f;
		float num3 = accumulated + advance;
		if (num3 < num && num3 + 0.001f < remaining)
		{
			return new ClampStepResult(null, num3);
		}
		return new ClampStepResult((num3 > num2) ? num2 : num3, 0f);
	}

	public static float? GetMarkTimeInSeconds(ULevelSequence levelSequence, string mark)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		UMovieScene movieScene = levelSequence.GetMovieScene();
		if (movieScene == null)
		{
			return null;
		}
		FFrameRate tickResolution = movieScene.TickResolution;
		if (tickResolution.Numerator == 0)
		{
			return null;
		}
		for (int i = 0; i < movieScene.MarkedFrames.Num(); i++)
		{
			FMovieSceneMarkedFrame val = movieScene.MarkedFrames.Get(i);
			if (val.Label == mark)
			{
				return (float)(val.FrameNumber.Value * tickResolution.Denominator) / (float)tickResolution.Numerator;
			}
		}
		return null;
	}
}
