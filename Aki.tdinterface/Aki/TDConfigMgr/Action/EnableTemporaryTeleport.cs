using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableTemporaryTeleport : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableTemporaryTeleport? FbInstance;

	protected EnableTemporaryTeleport_SetValue? PocoInterface;

	public virtual bool Enable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Enable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Enable;
		}
		set
		{
			GetOrCreatePoco().Enable = value;
		}
	}

	public virtual int RangeEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RangeEntity;
		}
		set
		{
			GetOrCreatePoco().RangeEntity = value;
		}
	}

	private EnableTemporaryTeleport_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new EnableTemporaryTeleport_SetValue());
	}

	public static EnableTemporaryTeleport Create(Aki.TDConfigMgr.Action.Fb.EnableTemporaryTeleport? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableTemporaryTeleport
		{
			FbInstance = instance
		};
	}

	public static EnableTemporaryTeleport CreateFromSetValue(EnableTemporaryTeleport_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableTemporaryTeleport
		{
			PocoInterface = value
		};
	}

	public EnableTemporaryTeleport_SetValue ToSetValue()
	{
		return new EnableTemporaryTeleport_SetValue
		{
			Enable = Enable,
			RangeEntity = RangeEntity
		};
	}
}
