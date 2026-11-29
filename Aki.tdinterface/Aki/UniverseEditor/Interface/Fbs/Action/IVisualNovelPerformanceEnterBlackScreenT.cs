using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPerformanceEnterBlackScreenT
{
	public EVisualNovelPerformanceType Type { get; set; }

	public float StartTime { get; set; }

	public TEaseCurveTypeUnion EaseCurve { get; set; }

	public float FadeInTime { get; set; }

	public EVisualNovelBlackScreenType ScreenType { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelPerformanceEnterBlackScreenT()
	{
		Type = EVisualNovelPerformanceType.Enter;
		StartTime = 0f;
		EaseCurve = null;
		FadeInTime = 0f;
		ScreenType = EVisualNovelBlackScreenType.Black;
		NullMask = 0;
	}
}
