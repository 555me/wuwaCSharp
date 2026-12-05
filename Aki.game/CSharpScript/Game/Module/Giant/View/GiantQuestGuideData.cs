using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Giant.View;

public class GiantQuestGuideData : IGiantQuestGuideData
{
	public required int AccessId { get; set; }

	public required List<int> GroupAccessIds { get; set; }

	public required int SkipConfigId { get; set; }

	public required int AnchorItemId { get; set; }

	public required string DescText { get; set; }

	public required string LockedText { get; set; }

	public required EGiantQuestGuideState State { get; set; }

	public required List<IGiantQuestGuideItemInfo> Items { get; set; }

	public required bool HasNew { get; set; }

	public required bool HasSkip { get; set; }

	public required Action<IGiantQuestGuideData> OnGoto { get; set; }
}
