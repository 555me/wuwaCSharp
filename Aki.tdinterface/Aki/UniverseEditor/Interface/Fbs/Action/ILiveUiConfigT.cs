namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUiConfigT
{
	public ELiveUiType Type { get; set; }

	public ILiveUiConfigT()
	{
		Type = ELiveUiType.Start;
	}
}
