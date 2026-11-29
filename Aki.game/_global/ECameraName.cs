using System;

public readonly struct ECameraName : IEquatable<ECameraName>
{
	private readonly string _Value;

	public static readonly ECameraName BlendCamera = new ECameraName("1001");

	public static readonly ECameraName PhantomBaseCamera = new ECameraName("1025");

	private ECameraName(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ECameraName other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is ECameraName other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ECameraName left, ECameraName right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ECameraName left, ECameraName right)
	{
		return !left.Equals(right);
	}
}
