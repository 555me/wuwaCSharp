namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUiHideConfigT
{
	public ELiveUiType Type { get; set; }

	public ILiveUiHideConfigT()
	{
		Type = ELiveUiType.Start;
	}
}
