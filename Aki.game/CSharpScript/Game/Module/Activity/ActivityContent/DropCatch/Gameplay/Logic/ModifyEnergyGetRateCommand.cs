namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class ModifyEnergyGetRateCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IModifyEnergyGetRateCommandParams modifyEnergyGetRateCommandParams = (IModifyEnergyGetRateCommandParams)@params;
		DropCatchGameplayAttribute energyGetRateAttr = context.GetLogicContext().GetEnergyGetRateAttr();
		context.GetLogicContext().GetGameplayModifierMgr().AddModifierToAttr(energyGetRateAttr, modifyEnergyGetRateCommandParams.Type, modifyEnergyGetRateCommandParams.Value, modifyEnergyGetRateCommandParams.Duration);
	}
}
