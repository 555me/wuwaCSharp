using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableSystem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableSystem? FbInstance;

	protected EnableSystem_SetValue? PocoInterface;

	public virtual ESystem SystemType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SystemType;
			}
			if (PocoInterface == null)
			{
				return (ESystem)0;
			}
			return PocoInterface.SystemType;
		}
		set
		{
			GetOrCreatePoco().SystemType = value;
		}
	}

	public virtual bool IsEnable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsEnable;
		}
		set
		{
			GetOrCreatePoco().IsEnable = value;
		}
	}

	private EnableSystem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableSystem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableSystem_SetValue());
	}

	public static EnableSystem Create(Aki.TDConfigMgr.Action.Fb.EnableSystem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableSystem
		{
			FbInstance = instance
		};
	}

	public static EnableSystem CreateFromSetValue(EnableSystem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableSystem
		{
			PocoInterface = value
		};
	}

	public EnableSystem_SetValue ToSetValue()
	{
		return new EnableSystem_SetValue
		{
			SystemType = SystemType,
			IsEnable = IsEnable
		};
	}
}
