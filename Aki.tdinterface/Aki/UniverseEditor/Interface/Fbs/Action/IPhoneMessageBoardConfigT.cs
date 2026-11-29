namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhoneMessageBoardConfigT
{
	public int PhoneMessageId { get; set; }

	public byte NullMask { get; set; }

	public IPhoneMessageBoardConfigT()
	{
		PhoneMessageId = 0;
		NullMask = 0;
	}
}
