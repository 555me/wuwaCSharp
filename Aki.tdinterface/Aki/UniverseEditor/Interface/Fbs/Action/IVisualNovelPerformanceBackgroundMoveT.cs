using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceBackgroundMoveT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public IVisualNovelPortraitTransformT StartTransform { get; set; }

	public IVisualNovelPortraitTransformT TargetTransform { get; set; }

	public TEaseCurveTypeUnion EaseCurve { get; set; }

	public float Duration { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceBackgroundMoveT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		StartTransform = null;
		TargetTransform = null;
		EaseCurve = null;
		Duration = 0f;
		NullMask = 0;
	}
}
