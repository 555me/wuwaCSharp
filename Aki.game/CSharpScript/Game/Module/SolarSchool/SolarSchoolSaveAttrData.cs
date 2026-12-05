namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolSaveAttrData(int activityId, ESolarSchoolSecondAttr attr, int value)
{
	public readonly int ActivityId = activityId;

	public readonly ESolarSchoolSecondAttr Attr = attr;

	public readonly int Value = value;
}
