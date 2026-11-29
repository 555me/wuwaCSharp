using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemPhoneMessageAttachment : ITalkItemPhoneMessageBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageAttachment Instance;

	public override EPhoneMessageType Type => (EPhoneMessageType)Instance.Type;

	public virtual int AttachmentId => Instance.AttachmentId;

	public static ITalkItemPhoneMessageAttachment Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageAttachment? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemPhoneMessageAttachment
		{
			Instance = instance.Value
		};
	}
}
