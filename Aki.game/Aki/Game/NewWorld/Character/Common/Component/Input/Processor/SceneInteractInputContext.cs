namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public readonly record struct SceneInteractInputContext(EntityHandle? PlayerHandle, EntityHandle? CurrentRoleHandle, Vector? CurrentRoleLocation);
