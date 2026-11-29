using CSharpScript.Game.Utils.Command;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public abstract class PlayerFollowerSwallowHandler : IPlayerFollowerHandler
{
	public CommandInvoker CommandInvoker { get; set; } = new CommandSwallowInvoker();

	public virtual IReceiver<ICommandTypeAddFollower> AddFollowerReceiver()
	{
		return new Receiver<ICommandTypeAddFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeAddFollower> _) =>
			{
			}
		};
	}

	public virtual IReceiver<ICommandTypeRemoveFollower> RemoveFollowerReceiver()
	{
		return new Receiver<ICommandTypeRemoveFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeRemoveFollower> _) =>
			{
			}
		};
	}

	public virtual IReceiver<ICommandTypeFlushFollower> FlushFollowerReceiver()
	{
		return new Receiver<ICommandTypeFlushFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeFlushFollower> _) =>
			{
			}
		};
	}

	public virtual bool HasFollower(long creatureDataId)
	{
		return false;
	}

	public virtual void OnClear()
	{
	}
}
