namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchDataLayersTransitionTypeT
{
	public ESwitchDataLayersTransitionType Type { get; set; }

	public ISwitchDataLayersTransitionTypeT()
	{
		Type = ESwitchDataLayersTransitionType.Sequence;
	}
}
