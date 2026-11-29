namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveScOperationT
{
	public ELiveScOperationType Type { get; set; }

	public ILiveScOperationT()
	{
		Type = ELiveScOperationType.Send;
	}
}
