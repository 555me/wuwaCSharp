using System;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreFriendData : IRewardExploreFriendData
{
	public string PlayerDesc { get; set; }

	public string PlayerName { get; set; }

	public string PlayerIndexPath { get; set; }

	public string PlayerIconPath { get; set; }

	public int PlayerId { get; set; }

	public int PlayerLevel { get; set; }

	public bool IsMyFriend { get; set; }

	public Action<int> OnClickCallback { get; set; }
}
