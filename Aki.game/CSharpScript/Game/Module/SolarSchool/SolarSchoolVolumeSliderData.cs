namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolVolumeSliderData : MultiTemplateGridDataBase<EFunction, SolarSchoolVolumeSliderItem>
{
	public SolarSchoolVolumeSliderData(EFunction functionId)
	{
		Data = functionId;
	}

	public override int GetTemplateIndex()
	{
		return 2;
	}

	public override SolarSchoolVolumeSliderItem CreateProxy()
	{
		return new SolarSchoolVolumeSliderItem();
	}
}
