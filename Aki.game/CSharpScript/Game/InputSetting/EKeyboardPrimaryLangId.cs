using System;

namespace CSharpScript.Game.InputSetting;

public readonly struct EKeyboardPrimaryLangId : IEquatable<EKeyboardPrimaryLangId>
{
	private readonly string _value;

	public static readonly EKeyboardPrimaryLangId Default = new EKeyboardPrimaryLangId("Default");

	public static readonly EKeyboardPrimaryLangId French = new EKeyboardPrimaryLangId("French");

	public static readonly EKeyboardPrimaryLangId German = new EKeyboardPrimaryLangId("German");

	public static readonly EKeyboardPrimaryLangId Italian = new EKeyboardPrimaryLangId("Italian");

	public static readonly EKeyboardPrimaryLangId Spanish = new EKeyboardPrimaryLangId("Spanish");

	public static readonly EKeyboardPrimaryLangId Swedish = new EKeyboardPrimaryLangId("Swedish");

	public static readonly EKeyboardPrimaryLangId Japanese = new EKeyboardPrimaryLangId("Japanese");

	public static readonly EKeyboardPrimaryLangId Russian = new EKeyboardPrimaryLangId("Russian");

	public static readonly EKeyboardPrimaryLangId Thai = new EKeyboardPrimaryLangId("Thai");

	private EKeyboardPrimaryLangId(string value)
	{
		_value = value;
	}

	public bool Equals(EKeyboardPrimaryLangId other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EKeyboardPrimaryLangId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (_value == null)
		{
			return 0;
		}
		return _value.GetHashCode();
	}

	public override string ToString()
	{
		return _value;
	}

	public static implicit operator string(EKeyboardPrimaryLangId id)
	{
		return id.ToString();
	}

	public static explicit operator EKeyboardPrimaryLangId(string value)
	{
		return new EKeyboardPrimaryLangId(value);
	}

	public static bool operator ==(EKeyboardPrimaryLangId left, EKeyboardPrimaryLangId right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EKeyboardPrimaryLangId left, EKeyboardPrimaryLangId right)
	{
		return !left.Equals(right);
	}
}
