namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAttrData
{
	public ESolarSchoolSecondAttr Attr { get; }

	public int BaseValue { get; set; }

	public int BonusValue { get; set; }

	public bool IsImportant { get; private set; }

	public SolarSchoolAttrData(ESolarSchoolSecondAttr attr)
	{
		Attr = attr;
	}

	public bool SetImportant(bool isImportant)
	{
		if (IsImportant == isImportant)
		{
			return false;
		}
		IsImportant = isImportant;
		return true;
	}
}
