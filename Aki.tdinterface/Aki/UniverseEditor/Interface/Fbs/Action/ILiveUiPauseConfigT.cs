namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUiPauseConfigT
{
	public ELiveUiType Type { get; set; }

	public ILiveUiPauseConfigT()
	{
		Type = ELiveUiType.Start;
	}
}
