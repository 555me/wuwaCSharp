namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetBehaviorPausedT
{
	public bool IsPaused { get; set; }

	public ISetBehaviorPausedT()
	{
		IsPaused = false;
	}
}
