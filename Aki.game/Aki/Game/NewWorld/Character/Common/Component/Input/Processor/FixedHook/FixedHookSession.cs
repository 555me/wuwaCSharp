using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

public sealed class FixedHookSession(long token, int pointId, int skillId, long serverEntityId, FixedHookPoint point, SceneInteractCommitContext commitContext, FixedHookNetGateway netGateway) : SceneInteractHookSessionBase<FixedHookPoint>(token, pointId, skillId, serverEntityId, point, commitContext)
{
	public FixedHookNetGateway NetGateway { get; } = netGateway;
}
