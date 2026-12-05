namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveClearScConfigT
{
	public ELiveScOperationType Type { get; set; }

	public ILiveClearScConfigT()
	{
		Type = ELiveScOperationType.Send;
	}
}
