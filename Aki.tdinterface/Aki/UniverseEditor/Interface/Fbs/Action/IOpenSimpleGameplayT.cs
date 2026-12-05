namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenSimpleGameplayT
{
	public TUiGameUnion GameplayConfig { get; set; }

	public string FinishSendSelfEvent { get; set; }

	public string FailSendSelfEvent { get; set; }

	public IOpenSimpleGameplayT()
	{
		GameplayConfig = null;
		FinishSendSelfEvent = null;
		FailSendSelfEvent = null;
	}
}
