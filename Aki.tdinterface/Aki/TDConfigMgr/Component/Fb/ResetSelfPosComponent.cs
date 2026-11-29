using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ResetSelfPosComponent : IComponentBase
{
	private IResetSelfPosComponent Instance;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual float ResetRadius => Instance.ResetRadius;

	public virtual bool? IsDisableResetPosAfterThrow
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsDisableResetPosAfterThrow;
		}
	}

	public virtual bool? IsResetPosAfterThrow
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsResetPosAfterThrow;
		}
	}

	public virtual float? ResetPosDelayTime
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.ResetPosDelayTime;
		}
	}

	public static ResetSelfPosComponent Create(IResetSelfPosComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ResetSelfPosComponent
		{
			Instance = instance.Value
		};
	}
}
