using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class PortalPlatformCaptureConfig(Dictionary<EPortalCaptureLevel, FSceneCaptureComponent2DParams> captureParams, Dictionary<EPortalCaptureLevel, double> levelMinDist)
{
	public Dictionary<EPortalCaptureLevel, FSceneCaptureComponent2DParams> CaptureParams = captureParams;

	public Dictionary<EPortalCaptureLevel, double> LevelMinDist = levelMinDist;
}
