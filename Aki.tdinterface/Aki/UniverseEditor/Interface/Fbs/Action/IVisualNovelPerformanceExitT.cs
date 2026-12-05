namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceExitT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public int WhoId { get; set; }

	public bool AllExit { get; set; }

	public float FadeOutTime { get; set; }

	public IVisualNovelRoleConfigT RoleConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceExitT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		WhoId = 0;
		AllExit = false;
		FadeOutTime = 0f;
		RoleConfig = null;
		NullMask = 0;
	}
}
