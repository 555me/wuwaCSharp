using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Giant.View;

public interface IGiantQuestGuideData
{
	int AccessId { get; set; }

	List<int> GroupAccessIds { get; set; }

	int SkipConfigId { get; set; }

	int AnchorItemId { get; set; }

	string DescText { get; set; }

	string LockedText { get; set; }

	EGiantQuestGuideState State { get; set; }

	List<IGiantQuestGuideItemInfo> Items { get; set; }

	bool HasNew { get; set; }

	bool HasSkip { get; set; }

	Action<IGiantQuestGuideData> OnGoto { get; set; }
}
