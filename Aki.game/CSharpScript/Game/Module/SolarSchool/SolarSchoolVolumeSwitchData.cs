namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolVolumeSwitchData : MultiTemplateGridDataBase<EFunction, SolarSchoolVolumeSwitchItem>
{
	public SolarSchoolVolumeSwitchData(EFunction functionId)
	{
		Data = functionId;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override SolarSchoolVolumeSwitchItem CreateProxy()
	{
		return new SolarSchoolVolumeSwitchItem();
	}
}
