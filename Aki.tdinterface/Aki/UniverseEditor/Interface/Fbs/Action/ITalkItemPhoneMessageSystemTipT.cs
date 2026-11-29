namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemPhoneMessageSystemTipT
{
	public EPhoneMessageType Type { get; set; }

	public ITalkItemPhoneMessageSystemTipT()
	{
		Type = EPhoneMessageType.Voice;
	}
}
