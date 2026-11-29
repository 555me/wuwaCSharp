namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenTransitionT
{
	public float TransitionDuration { get; set; }

	public string TransitionCurve { get; set; }

	public ISubScreenTransitionT()
	{
		TransitionDuration = 0f;
		TransitionCurve = null;
	}
}
