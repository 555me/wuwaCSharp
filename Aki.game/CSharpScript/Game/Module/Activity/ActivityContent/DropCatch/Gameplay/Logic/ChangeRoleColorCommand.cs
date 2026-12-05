namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class ChangeRoleColorCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IChangeRoleColorCommandParams changeRoleColorCommandParams = (IChangeRoleColorCommandParams)@params;
		context.GetLogicContext().GetProxy().GetGameplayView()?.GetRoleView()?.SetChangeColor(changeRoleColorCommandParams.UseChangeColor, changeRoleColorCommandParams.HexColor, changeRoleColorCommandParams.Duration);
	}
}
