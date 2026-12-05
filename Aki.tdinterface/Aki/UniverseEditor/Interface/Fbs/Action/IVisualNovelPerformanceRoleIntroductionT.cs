namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceRoleIntroductionT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public IVisualNovelRoleIntroductionSolarSchoolT RoleIntroductionConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceRoleIntroductionT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		RoleIntroductionConfig = null;
		NullMask = 0;
	}
}
