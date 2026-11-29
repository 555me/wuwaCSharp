using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DisableEntityLookAt : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DisableEntityLookAt? FbInstance;

	protected DisableEntityLookAt_SetValue? PocoInterface;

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

	private DisableEntityLookAt_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DisableEntityLookAt 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DisableEntityLookAt_SetValue());
	}

	public static DisableEntityLookAt Create(Aki.TDConfigMgr.Action.Fb.DisableEntityLookAt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DisableEntityLookAt
		{
			FbInstance = instance
		};
	}

	public static DisableEntityLookAt CreateFromSetValue(DisableEntityLookAt_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DisableEntityLookAt
		{
			PocoInterface = value
		};
	}

	public DisableEntityLookAt_SetValue ToSetValue()
	{
		return new DisableEntityLookAt_SetValue
		{
			Key = Key
		};
	}
}
