using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableEntityLookAt : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableEntityLookAt? FbInstance;

	protected EnableEntityLookAt_SetValue? PocoInterface;

	private ICheckFlowLookAt _OverrideLookAtTypeCache;

	private bool _OverrideLookAtTypeInited;

	public virtual string Key
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Key;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Key;
		}
		set
		{
			GetOrCreatePoco().Key = value;
		}
	}

	public virtual IDefaultLookAtType DefaultLookAtType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultLookAtType;
			}
			return PocoInterface?.DefaultLookAtType;
		}
		set
		{
			GetOrCreatePoco().DefaultLookAtType = value;
		}
	}

	public virtual ICheckFlowLookAt? OverrideLookAtType
	{
		get
		{
			if (_OverrideLookAtTypeInited)
			{
				return _OverrideLookAtTypeCache;
			}
			_OverrideLookAtTypeInited = true;
			if (FbInstance != null)
			{
				_OverrideLookAtTypeCache = ICheckFlowLookAt.Create(FbInstance.OverrideLookAtType);
			}
			else
			{
				_OverrideLookAtTypeCache = PocoInterface?.OverrideLookAtType;
			}
			return _OverrideLookAtTypeCache;
		}
		set
		{
			GetOrCreatePoco().OverrideLookAtType = value;
			_OverrideLookAtTypeInited = false;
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

	private EnableEntityLookAt_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableEntityLookAt 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableEntityLookAt_SetValue());
	}

	public static EnableEntityLookAt Create(Aki.TDConfigMgr.Action.Fb.EnableEntityLookAt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableEntityLookAt
		{
			FbInstance = instance
		};
	}

	public static EnableEntityLookAt CreateFromSetValue(EnableEntityLookAt_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableEntityLookAt
		{
			PocoInterface = value
		};
	}

	public EnableEntityLookAt_SetValue ToSetValue()
	{
		return new EnableEntityLookAt_SetValue
		{
			Key = Key,
			DefaultLookAtType = DefaultLookAtType,
			OverrideLookAtType = OverrideLookAtType,
			EntityIds = EntityIds
		};
	}
}
