namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableSubLevelTransitionTypeT
{
	public EEnableSubLevelTransitionType Type { get; set; }

	public IEnableSubLevelTransitionTypeT()
	{
		Type = EEnableSubLevelTransitionType.SceneCapture;
	}
}
