namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolAttrItemData(ESolarSchoolSecondAttr attr, int? delta = null)
{
	public readonly ESolarSchoolSecondAttr Attr = attr;

	public readonly int? Delta = delta;
}
