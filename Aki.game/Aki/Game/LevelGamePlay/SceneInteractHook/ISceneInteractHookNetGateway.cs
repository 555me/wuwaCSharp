namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public interface ISceneInteractHookNetGateway
{
	void SendHookStartRequest(long entityId);

	void SendHookExitRequest(long entityId, bool isInterrupted);

	void SendHookFinishRequest(long entityId);
}
