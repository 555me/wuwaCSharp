namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolShopBonusItemData(ESolarSchoolSecondAttr attr, int value)
{
	public readonly ESolarSchoolSecondAttr Attr = attr;

	public readonly int Value = value;
}
