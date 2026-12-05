namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class FullEnergyCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		context.GetLogicContext().GetGameplayRoleMgr().GetRole()?.FullEnergy();
	}
}
