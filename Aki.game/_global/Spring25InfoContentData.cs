using System.Collections.Generic;
using Aki.Protocol;

public class Spring25InfoContentData
{
	public required int TaskId;

	public required ActivityTaskState State;

	public required string NameTextId;

	public required string SubtitleTextId;

	public required List<string> SubtitleTextArgs;

	public required List<TItem> ItemList;

	public required bool IsDone;

	public required bool CanReward;

	public string? RightTextId;
}
