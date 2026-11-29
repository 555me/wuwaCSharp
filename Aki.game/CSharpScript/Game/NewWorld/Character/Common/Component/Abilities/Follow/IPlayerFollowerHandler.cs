using CSharpScript.Game.Utils.Command;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IPlayerFollowerHandler
{
	CommandInvoker CommandInvoker { get; }

	IReceiver<ICommandTypeAddFollower> AddFollowerReceiver();

	IReceiver<ICommandTypeRemoveFollower> RemoveFollowerReceiver();

	IReceiver<ICommandTypeFlushFollower> FlushFollowerReceiver();

	void OnClear();

	bool HasFollower(long creatureDataId);
}
