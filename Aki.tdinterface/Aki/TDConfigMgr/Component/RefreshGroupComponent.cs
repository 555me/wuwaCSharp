using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RefreshGroupComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RefreshGroupComponent? FbInstance;

	protected new RefreshGroupComponent_SetValue? PocoInterface;

	private IStateChangeConfig _StateChangeConfigCache;

	private bool _StateChangeConfigInited;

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

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual IRefreshContent RefreshContent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshContent;
			}
			return PocoInterface?.RefreshContent;
		}
		set
		{
			GetOrCreatePoco().RefreshContent = value;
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

	public virtual IStateChangeConfig? StateChangeConfig
	{
		get
		{
			if (_StateChangeConfigInited)
			{
				return _StateChangeConfigCache;
			}
			_StateChangeConfigInited = true;
			if (FbInstance != null)
			{
				_StateChangeConfigCache = IStateChangeConfig.Create(FbInstance.StateChangeConfig);
			}
			else
			{
				_StateChangeConfigCache = PocoInterface?.StateChangeConfig;
			}
			return _StateChangeConfigCache;
		}
		set
		{
			GetOrCreatePoco().StateChangeConfig = value;
			_StateChangeConfigInited = false;
		}
	}

	private RefreshGroupComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RefreshGroupComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RefreshGroupComponent_SetValue());
	}

	public static RefreshGroupComponent Create(Aki.TDConfigMgr.Component.Fb.RefreshGroupComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RefreshGroupComponent
		{
			FbInstance = instance
		};
	}

	public static RefreshGroupComponent CreateFromSetValue(RefreshGroupComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RefreshGroupComponent
		{
			PocoInterface = value
		};
	}

	public new RefreshGroupComponent_SetValue ToSetValue()
	{
		return new RefreshGroupComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			EntityIds = EntityIds,
			RefreshContent = RefreshContent,
			RefreshRule = RefreshRule,
			StateChangeConfig = StateChangeConfig
		};
	}
}
