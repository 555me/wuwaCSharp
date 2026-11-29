namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDeletePhoneMessageT
{
	public EPhoneSystemInteractType Type { get; set; }

	public int PhoneMessageId { get; set; }

	public byte NullMask { get; set; }

	public IDeletePhoneMessageT()
	{
		Type = EPhoneSystemInteractType.SendPhoneMessage;
		PhoneMessageId = 0;
		NullMask = 0;
	}
}
