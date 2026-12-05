using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceLeaveBlackScreenT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public TEaseCurveTypeUnion EaseCurve { get; set; }

	public float FadeOutTime { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceLeaveBlackScreenT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		EaseCurve = null;
		FadeOutTime = 0f;
		NullMask = 0;
	}
}
