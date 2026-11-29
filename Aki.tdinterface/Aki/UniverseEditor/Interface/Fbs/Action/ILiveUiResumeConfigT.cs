namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUiResumeConfigT
{
	public ELiveUiType Type { get; set; }

	public ILiveUiResumeConfigT()
	{
		Type = ELiveUiType.Start;
	}
}
