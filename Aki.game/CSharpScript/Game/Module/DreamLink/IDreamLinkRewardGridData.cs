using System;

namespace CSharpScript.Game.Module.DreamLink;

public interface IDreamLinkRewardGridData
{
	int RewardId { get; set; }

	TItem Item { get; set; }

	EActivityTaskState Status { get; set; }

	Action ReceiveDelegate { get; set; }
}
