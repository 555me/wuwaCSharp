using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AttachTargetComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AttachTargetComponent? FbInstance;

	protected new AttachTargetComponent_SetValue? PocoInterface;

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

	public virtual IAttachTarget? AttachTarget
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AttachTarget;
			}
			return PocoInterface?.AttachTarget;
		}
		set
		{
			GetOrCreatePoco().AttachTarget = value;
		}
	}

	public virtual EAttachRuleType? PosRule
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PosRule;
			}
			return PocoInterface?.PosRule;
		}
		set
		{
			GetOrCreatePoco().PosRule = value;
		}
	}

	public virtual EAttachRuleType? RotRule
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotRule;
			}
			return PocoInterface?.RotRule;
		}
		set
		{
			GetOrCreatePoco().RotRule = value;
		}
	}

	public virtual IAttachTiming? AttachTiming
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AttachTiming;
			}
			return PocoInterface?.AttachTiming;
		}
		set
		{
			GetOrCreatePoco().AttachTiming = value;
		}
	}

	private AttachTargetComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AttachTargetComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AttachTargetComponent_SetValue());
	}

	public static AttachTargetComponent Create(Aki.TDConfigMgr.Component.Fb.AttachTargetComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AttachTargetComponent
		{
			FbInstance = instance
		};
	}

	public static AttachTargetComponent CreateFromSetValue(AttachTargetComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AttachTargetComponent
		{
			PocoInterface = value
		};
	}

	public new AttachTargetComponent_SetValue ToSetValue()
	{
		return new AttachTargetComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AttachTarget = AttachTarget,
			PosRule = PosRule,
			RotRule = RotRule,
			AttachTiming = AttachTiming
		};
	}
}
