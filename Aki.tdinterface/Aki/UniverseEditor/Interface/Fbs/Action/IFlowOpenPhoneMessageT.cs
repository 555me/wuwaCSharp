namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowOpenPhoneMessageT
{
	public EPhoneSystemInteractType Type { get; set; }

	public IMessageBoardT PhoneBoardType { get; set; }

	public IFlowOpenPhoneMessageT()
	{
		Type = EPhoneSystemInteractType.SendPhoneMessage;
		PhoneBoardType = null;
	}
}
