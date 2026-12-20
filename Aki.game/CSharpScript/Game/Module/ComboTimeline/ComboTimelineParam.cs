using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineParam
{
	private const string ROLLBACK_MIN_BLACK_SCREEN_DURATION_MS = "ComboTimelineRollbackMinBlackScreenDurationMs";

	private const string REPLAY_FIXED_LOCATION = "ComboTimelineReplayFixedLocation";

	private const string REPLAY_FIXED_YAW = "ComboTimelineReplayFixedYaw";

	private const string PREPARE_SCREEN_REVEAL_DELAY_MS = "ComboTimelinePrepareScreenRevealDelayMs";

	private const string CAPTURE_HOLD_THRESHOLD_MS = "ComboTimelineCaptureHoldThresholdMs";

	public static ComboTimelineReplayParameters LoadReplayParameters()
	{
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("ComboTimelineReplayFixedLocation");
		return new ComboTimelineReplayParameters(ConfigCommonParamById.GetIntConfig("ComboTimelineRollbackMinBlackScreenDurationMs").Value, floatArrayConfig[0], floatArrayConfig[1], floatArrayConfig[2], ConfigCommonParamById.GetFloatConfig("ComboTimelineReplayFixedYaw").Value, ConfigCommonParamById.GetIntConfig("ComboTimelinePrepareScreenRevealDelayMs").Value);
	}

	public static ComboTimelineCaptureParameters LoadCaptureParameters()
	{
		return new ComboTimelineCaptureParameters(ConfigCommonParamById.GetIntConfig("ComboTimelineCaptureHoldThresholdMs").Value);
	}
}
