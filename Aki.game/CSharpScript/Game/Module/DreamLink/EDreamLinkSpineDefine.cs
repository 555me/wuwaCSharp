using System;

namespace CSharpScript.Game.Module.DreamLink;

public readonly struct EDreamLinkSpineDefine : IEquatable<EDreamLinkSpineDefine>
{
	private readonly string _Value;

	public static readonly EDreamLinkSpineDefine MainFemale = new EDreamLinkSpineDefine("nvzhu");

	public static readonly EDreamLinkSpineDefine MainMale = new EDreamLinkSpineDefine("nanzhu");

	public static readonly EDreamLinkSpineDefine Idle = new EDreamLinkSpineDefine("idle");

	public static readonly EDreamLinkSpineDefine Start = new EDreamLinkSpineDefine("start");

	private EDreamLinkSpineDefine(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EDreamLinkSpineDefine other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EDreamLinkSpineDefine other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EDreamLinkSpineDefine left, EDreamLinkSpineDefine right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EDreamLinkSpineDefine left, EDreamLinkSpineDefine right)
	{
		return !left.Equals(right);
	}
}
