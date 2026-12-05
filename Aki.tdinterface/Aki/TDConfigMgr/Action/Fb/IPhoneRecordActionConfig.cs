using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhoneRecordActionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhoneRecordActionConfig Instance;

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

	public virtual int? DialogProgress
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DialogProgress;
		}
	}

	public static IPhoneRecordActionConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhoneRecordActionConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhoneRecordActionConfig
		{
			Instance = instance.Value
		};
	}
}
