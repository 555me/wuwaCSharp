namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolVolumeTitleData : MultiTemplateGridDataBase<EFunction, SolarSchoolVolumeTitleItem>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override SolarSchoolVolumeTitleItem CreateProxy()
	{
		return new SolarSchoolVolumeTitleItem();
	}

	public override bool IsNavigable()
	{
		return false;
	}
}
