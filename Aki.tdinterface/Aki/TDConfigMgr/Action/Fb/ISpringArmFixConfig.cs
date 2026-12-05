using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISpringArmFixConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISpringArmFixConfig Instance;

	public virtual bool? LeftRightFix
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.LeftRightFix;
		}
	}

	public virtual bool? ForwardBackFix
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ForwardBackFix;
		}
	}

	public virtual bool? UpDownFix
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.UpDownFix;
		}
	}

	public static ISpringArmFixConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISpringArmFixConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpringArmFixConfig
		{
			Instance = instance.Value
		};
	}
}
