namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceEnterT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public int WhoId { get; set; }

	public IVisualNovelPortraitTransformT Transform { get; set; }

	public float FadeInTime { get; set; }

	public IVisualNovelRoleConfigT RoleConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceEnterT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		WhoId = 0;
		Transform = null;
		FadeInTime = 0f;
		RoleConfig = null;
		NullMask = 0;
	}
}
