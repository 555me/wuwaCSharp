namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemPhoneMessageAttachmentT
{
	public EPhoneMessageType Type { get; set; }

	public int AttachmentId { get; set; }

	public ITalkItemPhoneMessageAttachmentT()
	{
		Type = EPhoneMessageType.Voice;
		AttachmentId = 0;
	}
}
