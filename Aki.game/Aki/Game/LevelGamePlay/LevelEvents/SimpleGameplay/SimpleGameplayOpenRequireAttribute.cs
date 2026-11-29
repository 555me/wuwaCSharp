using System;

namespace Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class SimpleGameplayOpenRequireAttribute(ESimpleGameplayOpenRequirement requirements) : Attribute
{
	public ESimpleGameplayOpenRequirement Requirements { get; } = requirements;
}
