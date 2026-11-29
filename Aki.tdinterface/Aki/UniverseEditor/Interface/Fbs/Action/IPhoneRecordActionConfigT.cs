namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhoneRecordActionConfigT
{
	public int PhoneMessageId { get; set; }

	public int DialogProgress { get; set; }

	public byte NullMask { get; set; }

	public IPhoneRecordActionConfigT()
	{
		PhoneMessageId = 0;
		DialogProgress = 0;
		NullMask = 0;
	}
}
