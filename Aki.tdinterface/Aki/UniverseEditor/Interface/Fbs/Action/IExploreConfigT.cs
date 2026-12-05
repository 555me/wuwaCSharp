namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExploreConfigT
{
	public EExploreStateType Type { get; set; }

	public IExploreConfigT()
	{
		Type = EExploreStateType.TeleControl;
	}
}
