using System;

public readonly struct ESdkPopUpViewType : IEquatable<ESdkPopUpViewType>
{
	private readonly int _Value;

	public static readonly ESdkPopUpViewType Creating = new ESdkPopUpViewType(0);

	public static readonly ESdkPopUpViewType Login = new ESdkPopUpViewType(1);

	private ESdkPopUpViewType(int value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value.ToString();
	}

	public bool Equals(ESdkPopUpViewType other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is ESdkPopUpViewType other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value.GetHashCode();
	}

	public static bool operator ==(ESdkPopUpViewType left, ESdkPopUpViewType right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ESdkPopUpViewType left, ESdkPopUpViewType right)
	{
		return !left.Equals(right);
	}
}
