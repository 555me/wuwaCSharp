using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RefreshComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RefreshComponent? FbInstance;

	protected new RefreshComponent_SetValue? PocoInterface;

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

	public virtual IRefreshRule RefreshRule
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshRule;
			}
			return PocoInterface?.RefreshRule;
		}
		set
		{
			GetOrCreatePoco().RefreshRule = value;
		}
	}

	public virtual bool? IsDisableRefreshAfterDroppingReward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisableRefreshAfterDroppingReward;
			}
			return PocoInterface?.IsDisableRefreshAfterDroppingReward;
		}
		set
		{
			GetOrCreatePoco().IsDisableRefreshAfterDroppingReward = value;
		}
	}

	public virtual bool? IsResetOnDungeonRestart
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsResetOnDungeonRestart;
			}
			return PocoInterface?.IsResetOnDungeonRestart;
		}
		set
		{
			GetOrCreatePoco().IsResetOnDungeonRestart = value;
		}
	}

	private RefreshComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RefreshComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RefreshComponent_SetValue());
	}

	public static RefreshComponent Create(Aki.TDConfigMgr.Component.Fb.RefreshComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RefreshComponent
		{
			FbInstance = instance
		};
	}

	public static RefreshComponent CreateFromSetValue(RefreshComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RefreshComponent
		{
			PocoInterface = value
		};
	}

	public new RefreshComponent_SetValue ToSetValue()
	{
		return new RefreshComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			RefreshRule = RefreshRule,
			IsDisableRefreshAfterDroppingReward = IsDisableRefreshAfterDroppingReward,
			IsResetOnDungeonRestart = IsResetOnDungeonRestart
		};
	}
}
