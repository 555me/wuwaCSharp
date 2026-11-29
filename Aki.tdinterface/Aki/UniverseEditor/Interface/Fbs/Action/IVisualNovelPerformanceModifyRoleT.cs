namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceModifyRoleT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public int WhoId { get; set; }

	public IVisualNovelPortraitTransformT Transform { get; set; }

	public IVisualNovelRoleConfigT RoleConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceModifyRoleT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		WhoId = 0;
		Transform = null;
		RoleConfig = null;
		NullMask = 0;
	}
}
