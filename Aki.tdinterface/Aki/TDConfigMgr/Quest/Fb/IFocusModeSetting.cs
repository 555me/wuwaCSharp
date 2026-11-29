using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFocusModeSetting
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFocusModeSetting Instance;

	public virtual bool? CanOpenFocusMode
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CanOpenFocusMode;
		}
	}

	public virtual bool? IsFocusModeInherit
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsFocusModeInherit;
		}
	}

	public virtual bool? CanAcceptInFocusMode
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.CanAcceptInFocusMode;
		}
	}

	public virtual bool? IsFocusModeWhiteList
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.IsFocusModeWhiteList;
		}
	}

	public static IFocusModeSetting Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFocusModeSetting? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFocusModeSetting
		{
			Instance = instance.Value
		};
	}
}
