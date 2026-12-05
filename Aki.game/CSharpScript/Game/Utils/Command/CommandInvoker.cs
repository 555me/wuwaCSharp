using System.Collections.Generic;

namespace CSharpScript.Game.Utils.Command;

public class CommandInvoker
{
	private readonly Queue<IGameCommandBase> CommandQueue = new Queue<IGameCommandBase>(4);

	public void SubmitCommand<T>(IGameCommand<T> command, bool immediatelyExecuteCommands) where T : ICommandType
	{
		CommandQueue.Push((IGameCommandBase)command);
		if (immediatelyExecuteCommands)
		{
			ExecuteAllCommand();
		}
	}

	public void ExecuteAllCommand()
	{
		List<IGameCommandBase> notValidCommands = new List<IGameCommandBase>();
		for (int i = 0; i < CommandQueue.Size; i++)
		{
			IGameCommandBase gameCommandBase = CommandQueue.Get(i);
			if (gameCommandBase == null)
			{
				continue;
			}
			if (!(gameCommandBase is IGameCommand<ICommandTypeAddFollower> command))
			{
				if (!(gameCommandBase is IGameCommand<ICommandTypeRemoveFollower> command2))
				{
					if (gameCommandBase is IGameCommand<ICommandTypeFlushFollower> command3)
					{
						SingleCommandTask<ICommandTypeFlushFollower>(command3);
					}
				}
				else
				{
					SingleCommandTask<ICommandTypeRemoveFollower>(command2);
				}
			}
			else
			{
				SingleCommandTask<ICommandTypeAddFollower>(command);
			}
		}
		CommandQueue.Clear();
		foreach (IGameCommandBase item in notValidCommands)
		{
			CommandQueue.Push(item);
		}
		void SingleCommandTask<T>(IGameCommand<T> gameCommand) where T : notnull, ICommandType
		{
			bool flag = true;
			if (gameCommand is GameCommandWithValidators<T> gameCommandWithValidators)
			{
				foreach (IValidator validator in gameCommandWithValidators.Validators)
				{
					if (!validator.Validate())
					{
						notValidCommands.Add(gameCommand);
						flag = false;
						break;
					}
				}
			}
			if (flag && gameCommand != null && gameCommand.Params != null)
			{
				if (gameCommand.Execute != null)
				{
					gameCommand.Execute(gameCommand.Params);
				}
				if (gameCommand is IGameCommandWithReceivers<T> gameCommandWithReceivers)
				{
					foreach (IReceiver<T> receiver in gameCommandWithReceivers.Receivers)
					{
						receiver.ReceiveExecute(gameCommand.Params);
					}
				}
			}
		}
	}

	public void ClearAllCommand()
	{
		CommandQueue.Clear();
	}

	public void Undo()
	{
	}
}
