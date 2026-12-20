namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart;

public readonly record struct EntityPartPointVisibility(bool IsInShowAngle, bool IsInTriggerAngle, bool IsInScreen, bool IsBlocked, double CameraDot);
