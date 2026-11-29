using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDeletePhoneMessage : IPhoneSystemInteractBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDeletePhoneMessage Instance;

	public override EPhoneSystemInteractType Type => (EPhoneSystemInteractType)Instance.Type;

	public virtual int? PhoneMessageId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PhoneMessageId;
		}
	}

	public static IDeletePhoneMessage Create(Aki.UniverseEditor.Interface.Fbs.Action.IDeletePhoneMessage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDeletePhoneMessage
		{
			Instance = instance.Value
		};
	}
}
