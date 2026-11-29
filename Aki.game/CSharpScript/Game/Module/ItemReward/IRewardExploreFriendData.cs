using System;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardExploreFriendData
{
	string PlayerDesc { get; set; }

	string PlayerName { get; set; }

	string PlayerIndexPath { get; set; }

	string PlayerIconPath { get; set; }

	int PlayerId { get; set; }

	int PlayerLevel { get; set; }

	bool IsMyFriend { get; set; }

	Action<int> OnClickCallback { get; set; }
}
