using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public readonly record struct PlayerFollowerHandlerResolveResult(EPlayerFollowerHandlerResolveStatus Status, EPlayerFollowerHandlerType? HandlerType = null, EPlayerFollowerHandlerResolveType? ResolveType = null);
