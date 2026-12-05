using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceMoveT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public int WhoId { get; set; }

	public IVisualNovelPortraitTransformT Transform { get; set; }

	public TEaseCurveTypeUnion EaseCurve { get; set; }

	public float Duration { get; set; }

	public IVisualNovelRoleConfigT RoleConfig { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceMoveT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		WhoId = 0;
		Transform = null;
		EaseCurve = null;
		Duration = 0f;
		RoleConfig = null;
		NullMask = 0;
	}
}
