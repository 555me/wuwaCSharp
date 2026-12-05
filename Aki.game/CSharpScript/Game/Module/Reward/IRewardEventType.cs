using System;

namespace CSharpScript.Game.Module.Reward;

public interface IRewardEventType
{
	Action HandleItemReward { get; }

	Action HandleAddFightDropInfo { get; }

	Action HandleDeleteFightDropInfo { get; }
}
