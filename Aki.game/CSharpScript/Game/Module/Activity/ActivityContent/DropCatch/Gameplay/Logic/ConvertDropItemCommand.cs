namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class ConvertDropItemCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IConvertDropItemCommandParams convertDropItemCommandParams = (IConvertDropItemCommandParams)@params;
		context.GetLogicContext().GetGameplayDropItemMgr().ConvertDropItem(convertDropItemCommandParams.SourceItemId, convertDropItemCommandParams.TargetItemId, convertDropItemCommandParams.Duration);
	}
}
