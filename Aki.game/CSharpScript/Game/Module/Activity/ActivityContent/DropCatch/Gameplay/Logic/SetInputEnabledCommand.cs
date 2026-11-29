namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class SetInputEnabledCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		ISetInputEnabledCommandParams setInputEnabledCommandParams = (ISetInputEnabledCommandParams)@params;
		context.GetLogicContext().GetProxy().GetGameplayView()?.GetJoystickView()?.SetInputEnabled(setInputEnabledCommandParams.Enabled);
	}
}
