using System;

public readonly struct ETipsUiType : IEquatable<ETipsUiType>
{
	private readonly string _Value;

	public const string ItemTipsComponentValue = "ItemTipsComponent";

	public static readonly ETipsUiType ItemTipsComponent = new ETipsUiType("ItemTipsComponent");

	public const string PowerTipsItemValue = "PowerTipsItem";

	public static readonly ETipsUiType PowerTipsItem = new ETipsUiType("PowerTipsItem");

	public const string PersonalCardPreviewComponentValue = "PersonalCardPreviewComponent";

	public static readonly ETipsUiType PersonalCardPreviewComponent = new ETipsUiType("PersonalCardPreviewComponent");

	public const string PersonalHeadPreviewComponentValue = "PersonalHeadPreviewComponent";

	public static readonly ETipsUiType PersonalHeadPreviewComponent = new ETipsUiType("PersonalHeadPreviewComponent");

	public const string PersonalTitlePreviewComponentValue = "PersonalTitlePreviewComponent";

	public static readonly ETipsUiType PersonalTitlePreviewComponent = new ETipsUiType("PersonalTitlePreviewComponent");

	public const string HonamiStoryTipsItemValue = "HonamiStoryTipsItem";

	public static readonly ETipsUiType HonamiStoryTipsItem = new ETipsUiType("HonamiStoryTipsItem");

	public const string FurnitureTipsItemValue = "FurnitureTipsItem";

	public static readonly ETipsUiType FurnitureTipsItem = new ETipsUiType("FurnitureTipsItem");

	public const string PinballTipsItemValue = "PinballTipsItem";

	public static readonly ETipsUiType PinballTipsItem = new ETipsUiType("PinballTipsItem");

	public const string DiceGameTipsItemValue = "DiceGameTipsItem";

	public static readonly ETipsUiType DiceGameTipsItem = new ETipsUiType("DiceGameTipsItem");

	private ETipsUiType(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ETipsUiType other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is ETipsUiType other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ETipsUiType left, ETipsUiType right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ETipsUiType left, ETipsUiType right)
	{
		return !left.Equals(right);
	}
}
