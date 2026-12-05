namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class AddTimeCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IAddTimeCommandParams addTimeCommandParams = (IAddTimeCommandParams)@params;
		context.GetLogicContext().GetGameplayTimeMgr().AddTime(addTimeCommandParams.Time);
	}
}
