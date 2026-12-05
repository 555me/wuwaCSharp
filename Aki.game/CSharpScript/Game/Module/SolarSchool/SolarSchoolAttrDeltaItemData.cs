namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolAttrDeltaItemData
{
	public readonly ESolarSchoolSecondAttr Attr;

	public readonly int Delta;

	public readonly int FatigueBase;

	public readonly bool HasFatigueBase;

	public SolarSchoolAttrDeltaItemData(ESolarSchoolSecondAttr attr, int delta)
	{
		Attr = attr;
		Delta = delta;
		FatigueBase = 0;
		HasFatigueBase = false;
	}

	public SolarSchoolAttrDeltaItemData(ESolarSchoolSecondAttr attr, int delta, int fatigueBase)
	{
		Attr = attr;
		Delta = delta;
		FatigueBase = fatigueBase;
		HasFatigueBase = true;
	}
}
