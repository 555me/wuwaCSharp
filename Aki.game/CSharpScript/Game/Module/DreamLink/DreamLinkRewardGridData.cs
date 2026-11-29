using System;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRewardGridData : IDreamLinkRewardGridData
{
	public int RewardId { get; set; }

	public TItem Item { get; set; }

	public EActivityTaskState Status { get; set; }

	public Action ReceiveDelegate { get; set; }
}
