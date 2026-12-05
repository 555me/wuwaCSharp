using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhoneMessageConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhoneMessageConfig Instance;

	public virtual bool? IsJumpToFirstOption
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsJumpToFirstOption;
		}
	}

	public static IPhoneMessageConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhoneMessageConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhoneMessageConfig
		{
			Instance = instance.Value
		};
	}
}
