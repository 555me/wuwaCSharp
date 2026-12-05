namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUiFinishConfigT
{
	public ELiveUiType Type { get; set; }

	public int SettlementId { get; set; }

	public ILiveUiFinishConfigT()
	{
		Type = ELiveUiType.Start;
		SettlementId = 0;
	}
}
