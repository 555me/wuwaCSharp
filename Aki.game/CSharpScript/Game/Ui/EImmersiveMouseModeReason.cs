using System;

namespace CSharpScript.Game.Ui;

public readonly struct EImmersiveMouseModeReason : IEquatable<EImmersiveMouseModeReason>
{
	private readonly string _Value;

	public static readonly EImmersiveMouseModeReason Qte = new EImmersiveMouseModeReason("Qte");

	public static readonly EImmersiveMouseModeReason Qta = new EImmersiveMouseModeReason("Qta");

	public static readonly EImmersiveMouseModeReason PlotAutoSelectOptionHover = new EImmersiveMouseModeReason("PlotAutoSelectOptionHover");

	private EImmersiveMouseModeReason(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EImmersiveMouseModeReason other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EImmersiveMouseModeReason other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EImmersiveMouseModeReason left, EImmersiveMouseModeReason right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EImmersiveMouseModeReason left, EImmersiveMouseModeReason right)
	{
		return !left.Equals(right);
	}
}
