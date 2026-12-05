namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelRoleIntroductionSolarSchoolT
{
	public EVisualNovelSubType Type { get; set; }

	public int IntroductionId { get; set; }

	public float Duration { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelRoleIntroductionSolarSchoolT()
	{
		Type = EVisualNovelSubType.SolarSchool;
		IntroductionId = 0;
		Duration = 0f;
		NullMask = 0;
	}
}
