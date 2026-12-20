using System;

namespace Aki.Game.Module.Chronicle.View;

public sealed class ChronicleQuestAreaData(int areaId, int finishedCount, int totalCount, bool expanded, Action<int, bool> onExpandedChanged)
{
	public int AreaId { get; } = areaId;

	public int FinishedCount { get; } = finishedCount;

	public int TotalCount { get; } = totalCount;

	public bool Expanded { get; } = expanded;

	public Action<int, bool> OnExpandedChanged { get; } = onExpandedChanged;
}
