using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRefreshGroup : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IRefreshGroup? FbInstance;

	protected new IRefreshGroup_SetValue? PocoInterface;

	private ICylinder _IsUesCylinderCache;

	private bool _IsUesCylinderInited;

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

	public virtual int RefreshInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshInterval;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RefreshInterval;
		}
		set
		{
			GetOrCreatePoco().RefreshInterval = value;
		}
	}

	public virtual bool DelayRefresh
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayRefresh;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.DelayRefresh;
		}
		set
		{
			GetOrCreatePoco().DelayRefresh = value;
		}
	}

	public virtual List<int> EntityIdList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIdList;
			}
			return PocoInterface?.EntityIdList;
		}
		set
		{
			GetOrCreatePoco().EntityIdList = value;
		}
	}

	public virtual ICylinder IsUesCylinder
	{
		get
		{
			if (_IsUesCylinderInited)
			{
				return _IsUesCylinderCache;
			}
			_IsUesCylinderInited = true;
			if (FbInstance != null)
			{
				_IsUesCylinderCache = ICylinder.Create(FbInstance.IsUesCylinder);
			}
			else
			{
				_IsUesCylinderCache = PocoInterface?.IsUesCylinder;
			}
			return _IsUesCylinderCache;
		}
		set
		{
			GetOrCreatePoco().IsUesCylinder = value;
			_IsUesCylinderInited = false;
		}
	}

	private IRefreshGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRefreshGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRefreshGroup_SetValue());
	}

	public static IRefreshGroup Create(Aki.TDConfigMgr.Component.Fb.IRefreshGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRefreshGroup
		{
			FbInstance = instance
		};
	}

	public static IRefreshGroup CreateFromSetValue(IRefreshGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRefreshGroup
		{
			PocoInterface = value
		};
	}

	public new IRefreshGroup_SetValue ToSetValue()
	{
		return new IRefreshGroup_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			RefreshInterval = RefreshInterval,
			DelayRefresh = DelayRefresh,
			EntityIdList = EntityIdList,
			IsUesCylinder = IsUesCylinder
		};
	}
}
