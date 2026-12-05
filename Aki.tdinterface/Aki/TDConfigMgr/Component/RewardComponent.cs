using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RewardComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RewardComponent? FbInstance;

	protected new RewardComponent_SetValue? PocoInterface;

	private IRewardRefreshConfig _RefreshConfigCache;

	private bool _RefreshConfigInited;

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

	public virtual int RewardId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RewardId;
		}
		set
		{
			GetOrCreatePoco().RewardId = value;
		}
	}

	public virtual ERewardType RewardType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardType;
			}
			if (PocoInterface == null)
			{
				return ERewardType.Nearby;
			}
			return PocoInterface.RewardType;
		}
		set
		{
			GetOrCreatePoco().RewardType = value;
		}
	}

	public virtual EDropEvent? DropOnEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DropOnEvent;
			}
			return PocoInterface?.DropOnEvent;
		}
		set
		{
			GetOrCreatePoco().DropOnEvent = value;
		}
	}

	public virtual IRewardRefreshConfig? RefreshConfig
	{
		get
		{
			if (_RefreshConfigInited)
			{
				return _RefreshConfigCache;
			}
			_RefreshConfigInited = true;
			if (FbInstance != null)
			{
				_RefreshConfigCache = IRewardRefreshConfig.Create(FbInstance.RefreshConfig);
			}
			else
			{
				_RefreshConfigCache = PocoInterface?.RefreshConfig;
			}
			return _RefreshConfigCache;
		}
		set
		{
			GetOrCreatePoco().RefreshConfig = value;
			_RefreshConfigInited = false;
		}
	}

	public virtual List<int>? RewardIdList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardIdList;
			}
			return PocoInterface?.RewardIdList;
		}
		set
		{
			GetOrCreatePoco().RewardIdList = value;
		}
	}

	private RewardComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RewardComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RewardComponent_SetValue());
	}

	public static RewardComponent Create(Aki.TDConfigMgr.Component.Fb.RewardComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RewardComponent
		{
			FbInstance = instance
		};
	}

	public static RewardComponent CreateFromSetValue(RewardComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RewardComponent
		{
			PocoInterface = value
		};
	}

	public new RewardComponent_SetValue ToSetValue()
	{
		return new RewardComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			RewardId = RewardId,
			RewardType = RewardType,
			DropOnEvent = DropOnEvent,
			RefreshConfig = RefreshConfig,
			RewardIdList = RewardIdList
		};
	}
}
