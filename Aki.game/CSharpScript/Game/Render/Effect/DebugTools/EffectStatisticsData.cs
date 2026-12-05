using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Statistics;

namespace CSharpScript.Game.Render.Effect.DebugTools;

public class EffectStatisticsData
{
	public int RegisteredCountInterval;

	public int ReleasedCountInterval;

	public int CurrentCount;

	public int TickInFrameCount;

	public List<UEffectStatisticsEntryData_C>? Entries;
}
