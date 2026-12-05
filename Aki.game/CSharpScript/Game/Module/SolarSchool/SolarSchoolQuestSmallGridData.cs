namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestSmallGridData : MultiTemplateGridDataBase<int, SolarSchoolQuestSmallItem>
{
	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override SolarSchoolQuestSmallItem CreateProxy()
	{
		return new SolarSchoolQuestSmallItem();
	}
}
