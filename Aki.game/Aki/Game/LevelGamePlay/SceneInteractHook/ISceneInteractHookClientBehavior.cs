namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public interface ISceneInteractHookClientBehavior
{
	void ExecuteClientHook();

	void ExecuteClientMidway();

	void ExecuteClientEndpoint();
}
