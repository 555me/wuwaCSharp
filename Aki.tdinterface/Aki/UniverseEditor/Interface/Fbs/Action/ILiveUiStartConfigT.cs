namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUiStartConfigT
{
	public ELiveUiType Type { get; set; }

	public ILiveUiStartConfigT()
	{
		Type = ELiveUiType.Start;
	}
}
