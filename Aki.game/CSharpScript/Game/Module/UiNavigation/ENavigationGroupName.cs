using System;

namespace CSharpScript.Game.Module.UiNavigation;

public readonly struct ENavigationGroupName : IEquatable<ENavigationGroupName>
{
	private readonly string _value;

	public static readonly ENavigationGroupName NewSoundDetectItemGroup = new ENavigationGroupName("Group3");

	private ENavigationGroupName(string value)
	{
		_value = value;
	}

	public override string ToString()
	{
		return _value;
	}

	public bool Equals(ENavigationGroupName other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ENavigationGroupName other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ENavigationGroupName left, ENavigationGroupName right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ENavigationGroupName left, ENavigationGroupName right)
	{
		return !left.Equals(right);
	}

	public static implicit operator string(ENavigationGroupName id)
	{
		return id.ToString();
	}
}
