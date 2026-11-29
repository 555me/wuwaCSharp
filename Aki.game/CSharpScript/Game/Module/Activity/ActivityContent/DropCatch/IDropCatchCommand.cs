namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public interface IDropCatchCommand
{
	void Execute(ICommandContext context, object? @params);
}
