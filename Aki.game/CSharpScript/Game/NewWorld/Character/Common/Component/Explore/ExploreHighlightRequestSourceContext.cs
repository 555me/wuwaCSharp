using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public readonly struct ExploreHighlightRequestSourceContext(EExploreHighlightRequestSourceType sourceType, int? sourceId) : IEquatable<ExploreHighlightRequestSourceContext>
{
	public EExploreHighlightRequestSourceType SourceType { get; } = sourceType;

	public int? SourceId { get; } = sourceId;

	public static ExploreHighlightRequestSourceContext BehaviorTreeEvent(int? sourceId = null)
	{
		return new ExploreHighlightRequestSourceContext(EExploreHighlightRequestSourceType.BehaviorTreeEvent, sourceId);
	}

	public static ExploreHighlightRequestSourceContext Gameplay(int? sourceId = null)
	{
		return new ExploreHighlightRequestSourceContext(EExploreHighlightRequestSourceType.Gameplay, sourceId);
	}

	public static ExploreHighlightRequestSourceContext Component(int? sourceId = null)
	{
		return new ExploreHighlightRequestSourceContext(EExploreHighlightRequestSourceType.Component, sourceId);
	}

	public bool Equals(ExploreHighlightRequestSourceContext other)
	{
		if (SourceType == other.SourceType)
		{
			return SourceId == other.SourceId;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ExploreHighlightRequestSourceContext other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(SourceType, SourceId);
	}

	public static bool operator ==(ExploreHighlightRequestSourceContext left, ExploreHighlightRequestSourceContext right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ExploreHighlightRequestSourceContext left, ExploreHighlightRequestSourceContext right)
	{
		return !left.Equals(right);
	}
}
