namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUiShowConfigT
{
	public ELiveUiType Type { get; set; }

	public ILiveUiShowConfigT()
	{
		Type = ELiveUiType.Start;
	}
}
