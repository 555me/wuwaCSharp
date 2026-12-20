namespace Aki.Game.LevelGamePlay.SceneInteract;

public readonly record struct SceneInteractCommitContext(EntityHandle PlayerHandle, EntityHandle CurrentRoleHandle, long SessionToken);
