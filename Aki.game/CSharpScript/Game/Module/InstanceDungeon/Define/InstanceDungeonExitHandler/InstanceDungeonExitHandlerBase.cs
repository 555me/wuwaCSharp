namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public abstract class InstanceDungeonExitHandlerBase
{
	public abstract bool Checker();

	public abstract void HandleExit(InstanceDungeonExitHandlerData? param);
}
