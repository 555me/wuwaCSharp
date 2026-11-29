namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class AddShieldCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IAddShieldCommandParams addShieldCommandParams = (IAddShieldCommandParams)@params;
		context.GetLogicContext().GetGameplayRoleMgr().GetRole()?.AddShield(addShieldCommandParams.Time);
	}
}
