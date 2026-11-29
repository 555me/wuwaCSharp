namespace CSharpScript.Game.Utils.Command;

public class CommandSwallowInvoker : CommandInvoker
{
	public new void SubmitCommand<T>(IGameCommand<T> command, bool immediatelyExecuteCommands) where T : ICommandType
	{
	}

	public new void ExecuteAllCommand()
	{
	}

	public new void Undo()
	{
	}
}
