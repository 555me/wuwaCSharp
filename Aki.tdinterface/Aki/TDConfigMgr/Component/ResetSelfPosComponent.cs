using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ResetSelfPosComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ResetSelfPosComponent? FbInstance;

	protected new ResetSelfPosComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual float ResetRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetRadius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ResetRadius;
		}
		set
		{
			GetOrCreatePoco().ResetRadius = value;
		}
	}

	public virtual bool? IsDisableResetPosAfterThrow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisableResetPosAfterThrow;
			}
			return PocoInterface?.IsDisableResetPosAfterThrow;
		}
		set
		{
			GetOrCreatePoco().IsDisableResetPosAfterThrow = value;
		}
	}

	public virtual bool? IsResetPosAfterThrow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsResetPosAfterThrow;
			}
			return PocoInterface?.IsResetPosAfterThrow;
		}
		set
		{
			GetOrCreatePoco().IsResetPosAfterThrow = value;
		}
	}

	public virtual float? ResetPosDelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetPosDelayTime;
			}
			return PocoInterface?.ResetPosDelayTime;
		}
		set
		{
			GetOrCreatePoco().ResetPosDelayTime = value;
		}
	}

	private ResetSelfPosComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ResetSelfPosComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ResetSelfPosComponent_SetValue());
	}

	public static ResetSelfPosComponent Create(Aki.TDConfigMgr.Component.Fb.ResetSelfPosComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ResetSelfPosComponent
		{
			FbInstance = instance
		};
	}

	public static ResetSelfPosComponent CreateFromSetValue(ResetSelfPosComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ResetSelfPosComponent
		{
			PocoInterface = value
		};
	}

	public new ResetSelfPosComponent_SetValue ToSetValue()
	{
		return new ResetSelfPosComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ResetRadius = ResetRadius,
			IsDisableResetPosAfterThrow = IsDisableResetPosAfterThrow,
			IsResetPosAfterThrow = IsResetPosAfterThrow,
			ResetPosDelayTime = ResetPosDelayTime
		};
	}
}
