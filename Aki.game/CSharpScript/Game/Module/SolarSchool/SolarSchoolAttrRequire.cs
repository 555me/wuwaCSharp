namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolAttrRequire(ESolarSchoolSecondAttr attr, int requireValue)
{
	public readonly ESolarSchoolSecondAttr Attr = attr;

	public readonly int RequireValue = requireValue;
}
