namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class CrazyModeCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		context.GetLogicContext().GetProxy().GetGameplayView()?.RefreshCrazyMode(isCrazyMode: true);
	}
}
