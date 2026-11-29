namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class AddEnergyCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IAddEnergyCommandParams addEnergyCommandParams = (IAddEnergyCommandParams)@params;
		context.GetLogicContext().GetGameplayRoleMgr().GetRole()?.AddEnergy(addEnergyCommandParams.Energy, addEnergyCommandParams.IsCalRate);
	}
}
