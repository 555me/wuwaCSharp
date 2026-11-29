namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemPhoneMessageBaseT
{
	public EPhoneMessageType Type { get; set; }

	public ITalkItemPhoneMessageBaseT()
	{
		Type = EPhoneMessageType.Voice;
	}
}
