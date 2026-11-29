using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

internal struct EFunPlayTextKey : IEquatable<EFunPlayTextKey>
{
	private readonly string _Value;

	public static readonly EFunPlayTextKey GotoMain = new EFunPlayTextKey("PrefabTextItem_708485707_Text");

	public static readonly EFunPlayTextKey NoComment = new EFunPlayTextKey("Activity_105900001_Lock");

	public static readonly EFunPlayTextKey UnlockTxt = new EFunPlayTextKey("Activity_105900001_Locktime");

	private EFunPlayTextKey(string value)
	{
		_Value = value;
	}

	public override readonly string ToString()
	{
		return _Value;
	}

	public bool Equals(EFunPlayTextKey other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EFunPlayTextKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EFunPlayTextKey left, EFunPlayTextKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EFunPlayTextKey left, EFunPlayTextKey right)
	{
		return !left.Equals(right);
	}
}
