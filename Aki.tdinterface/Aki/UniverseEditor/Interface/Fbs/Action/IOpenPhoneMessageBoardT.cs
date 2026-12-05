namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenPhoneMessageBoardT
{
	public EPhoneSystemInteractType Type { get; set; }

	public IMessageBoardT PhoneBoardType { get; set; }

	public IOpenPhoneMessageBoardT()
	{
		Type = EPhoneSystemInteractType.SendPhoneMessage;
		PhoneBoardType = null;
	}
}
