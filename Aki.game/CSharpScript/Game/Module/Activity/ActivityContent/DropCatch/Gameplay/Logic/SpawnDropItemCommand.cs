namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class SpawnDropItemCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ISpawnDropItemCommandParams spawnDropItemCommandParams = (ISpawnDropItemCommandParams)@params;
		context.GetLogicContext().GetGameplayDropItemMgr().SpawnDropItem(spawnDropItemCommandParams.ItemId, spawnDropItemCommandParams.PosX);
	}
}
