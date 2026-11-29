namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class MoveRoleCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IMoveRoleCommandParams moveRoleCommandParams = (IMoveRoleCommandParams)@params;
		context.GetLogicContext().GetGameplayInputMgr().SetMoveDirectionCommand(moveRoleCommandParams.Direction, moveRoleCommandParams.Duration);
	}
}
