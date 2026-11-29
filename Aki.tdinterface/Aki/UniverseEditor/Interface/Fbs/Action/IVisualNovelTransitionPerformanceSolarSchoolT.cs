namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelTransitionPerformanceSolarSchoolT
{
	public EVisualNovelSubType Type { get; set; }

	public TVisualNovelTransitionConfigUnion TransitionConfig { get; set; }

	public IVisualNovelTransitionPerformanceSolarSchoolT()
	{
		Type = EVisualNovelSubType.SolarSchool;
		TransitionConfig = null;
	}
}
