using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public readonly struct ExploreHighlightRequestHandle : IEquatable<ExploreHighlightRequestHandle>
{
	public static readonly ExploreHighlightRequestHandle Invalid;

	internal long RequestId { get; }

	public bool IsValid => RequestId != 0;

	internal ExploreHighlightRequestHandle(long requestId)
	{
		RequestId = requestId;
	}

	public bool Equals(ExploreHighlightRequestHandle other)
	{
		return RequestId == other.RequestId;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ExploreHighlightRequestHandle other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return RequestId.GetHashCode();
	}

	public static bool operator ==(ExploreHighlightRequestHandle left, ExploreHighlightRequestHandle right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ExploreHighlightRequestHandle left, ExploreHighlightRequestHandle right)
	{
		return !left.Equals(right);
	}
}
