using System;

namespace Aki.Game.NewWorld.MechaScore;

public sealed class MechaScoreRule
{
	public EMechaScoreEventType EventType;

	public int FrameEventId;

	public EMechaScoreFrameEventType FrameEventType;

	public int GroupId;

	public int ReportGroupId;

	public int ScoreId;

	public int ScoreItemStyleType;

	public int ScoreValue;

	public int[] StyleUpgradeThreshold = Array.Empty<int>();

	public int TagId;

	public string? TagName;

	public EMechaScoreTagScoreType TagScoreType;

	public string? Tid;

	public int TriggerIntervalMs;

	public int UiStyleType;

	public string? WwiseEventName;
}
