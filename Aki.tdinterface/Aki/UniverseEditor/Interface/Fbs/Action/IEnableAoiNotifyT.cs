namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableAoiNotifyT
{
	public EAoiNotifyState State { get; set; }

	public IEnableAoiNotifyT()
	{
		State = EAoiNotifyState.Open;
	}
}
