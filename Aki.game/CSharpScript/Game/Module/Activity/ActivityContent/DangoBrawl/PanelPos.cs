using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public struct PanelPos(int rowIndex, int colIndex) : IEquatable<PanelPos>
{
	public int ColIndex = colIndex;

	public int RowIndex = rowIndex;

	public bool Equals(PanelPos other)
	{
		if (RowIndex == other.RowIndex)
		{
			return ColIndex == other.ColIndex;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is PanelPos other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (RowIndex << 16) ^ ColIndex;
	}

	public static bool operator ==(PanelPos left, PanelPos right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(PanelPos left, PanelPos right)
	{
		return !left.Equals(right);
	}
}
