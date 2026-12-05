namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelActivityActionSolarSchoolT
{
	public EVisualNovelSubType Type { get; set; }

	public int SolarSchoolActionId { get; set; }

	public IVisualNovelActivityActionSolarSchoolT()
	{
		Type = EVisualNovelSubType.SolarSchool;
		SolarSchoolActionId = 0;
	}
}
