using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhoneMessageBoardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhoneMessageBoardConfig Instance;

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

	public static IPhoneMessageBoardConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhoneMessageBoardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhoneMessageBoardConfig
		{
			Instance = instance.Value
		};
	}
}
