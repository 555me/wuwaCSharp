using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPartHitConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IPartHitConfig? FbInstance;

	protected IPartHitConfig_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	public virtual string PartName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PartName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PartName;
		}
		set
		{
			GetOrCreatePoco().PartName = value;
		}
	}

	public virtual IHitBulletType? HitBullets
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitBullets;
			}
			return PocoInterface?.HitBullets;
		}
		set
		{
			GetOrCreatePoco().HitBullets = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(actions[i]));
					}
				}
			}
			else
			{
				_ActionsCache = PocoInterface?.Actions;
			}
			return _ActionsCache;
		}
		set
		{
			GetOrCreatePoco().Actions = value;
			_ActionsInited = false;
		}
	}

	private IPartHitConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPartHitConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPartHitConfig_SetValue());
	}

	public static IPartHitConfig Create(Aki.TDConfigMgr.Component.Fb.IPartHitConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPartHitConfig
		{
			FbInstance = instance
		};
	}

	public static IPartHitConfig CreateFromSetValue(IPartHitConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPartHitConfig
		{
			PocoInterface = value
		};
	}

	public IPartHitConfig_SetValue ToSetValue()
	{
		return new IPartHitConfig_SetValue
		{
			PartName = PartName,
			HitBullets = HitBullets,
			Actions = Actions
		};
	}
}
