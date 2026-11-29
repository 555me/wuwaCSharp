using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;

public class SplineConstrainedCommonDefineConstants : IStaticVariableResetter
{
	public const string DEBUG_KEY = "SplineConstrainedDrag";

	public const int DEBUG_DRAW_SEGMENTS = 16;

	public const int DEBUG_DRAW_DURATION = 0;

	public const int DEBUG_MAGNETIC_SPHERE_RADIUS = 20;

	public const int DEBUG_TEXT_VERTICAL_OFFSET = 80;

	public const int GAMEPAD_AXIS_TO_PIXEL_PER_SECOND = 800;

	public const float GAMEPAD_AXIS_DEADZONE = 0.05f;

	public const float DRAGGABLE_SELECTED_MOVING_SPEED_THRESHOLD = 0.1f;

	public const float DRAGGABLE_MOVING_LATCH_RELEASE_DELAY_SECONDS = 0.2f;

	public const int MAGNETIC_TIMER_INTERVAL_MS = 20;

	public const float MIN_ACTOR_SCREEN_PX = 1f;

	public const int MAX_SCREEN_DEGENERATE_FRAMES = 5;

	public const float MAX_STEP_SECONDS = 1f / 30f;

	public const float CONVERGE_SPEED_THRESHOLD = 0.01f;

	public const float CONVERGE_POS_THRESHOLD = 0.5f;

	public const int MAGNETIC_STIFFNESS = 50;

	public const int MAGNETIC_DAMPING = 10;

	public const int MAGNETIC_BUFFER_CAPACITY = 128;

	public static Dictionary<EGameQualitySettingLevel, int> magneticCoarseSampleCountByQuality;

	public const double MAGNETIC_COARSE_SAMPLE_MIN_DISTANCE = 0.5;

	public const string DRAGGABLE_STATE_PARAM_NAME_STATE1 = "EnableState1";

	public const string DRAGGABLE_STATE_PARAM_NAME_STATE2 = "EnableState2";

	public const string DRAGGABLE_STATE_PARAM_NAME_STATE3 = "EnableState3";

	public const string DRAG_ACTOR_PLAY_GUIDE_ID_KEY = "DragActorPlayGuideGroupId";

	public const int DEFAULT_DRAG_ACTOR_PLAY_GUIDE_ID = 10001;

	private static int GetMagneticCoarseSampleCountByQuality(EGameQualitySettingLevel level)
	{
		return level switch
		{
			EGameQualitySettingLevel.VeryLow => 16, 
			EGameQualitySettingLevel.Low => 20, 
			EGameQualitySettingLevel.Middle => 28, 
			EGameQualitySettingLevel.High => 36, 
			EGameQualitySettingLevel.VeryHigh => 48, 
			EGameQualitySettingLevel.Highest => 64, 
		};
	}

	static SplineConstrainedCommonDefineConstants()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		magneticCoarseSampleCountByQuality = new Dictionary<EGameQualitySettingLevel, int>();
		foreach (EGameQualitySettingLevel value in Enum.GetValues(typeof(EGameQualitySettingLevel)))
		{
			magneticCoarseSampleCountByQuality[value] = GetMagneticCoarseSampleCountByQuality(value);
		}
	}

	public static void ResetStaticDefaultValue()
	{
		magneticCoarseSampleCountByQuality = null;
	}
}
