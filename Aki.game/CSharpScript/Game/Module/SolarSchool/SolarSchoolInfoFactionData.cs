namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolInfoFactionData
{
	public ESolarSchoolInfluence Influence { get; }

	public int Level { get; }

	public string? IconPath { get; }

	public SolarSchoolInfoFactionData(ESolarSchoolInfluence influence, int level, string? iconPath)
	{
		Influence = influence;
		Level = level;
		IconPath = iconPath;
	}
}
