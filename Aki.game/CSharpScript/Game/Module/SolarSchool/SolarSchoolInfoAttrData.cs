namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolInfoAttrData
{
	public ESolarSchoolSecondAttr Attr { get; }

	public string? NameTextId { get; }

	public string? IconPath { get; }

	public string? RankIconPath { get; }

	public int Value { get; }

	public float RankRatio { get; }

	public SolarSchoolInfoAttrData(ESolarSchoolSecondAttr attr, string? nameTextId, string? iconPath, string? rankIconPath, int value, float rankRatio)
	{
		Attr = attr;
		NameTextId = nameTextId;
		IconPath = iconPath;
		RankIconPath = rankIconPath;
		Value = value;
		RankRatio = rankRatio;
	}
}
