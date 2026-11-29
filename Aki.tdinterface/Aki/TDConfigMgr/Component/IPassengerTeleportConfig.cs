using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPassengerTeleportConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IPassengerTeleportConfig? FbInstance;

	protected IPassengerTeleportConfig_SetValue? PocoInterface;

	private PosA _PosACache;

	private bool _PosAInited;

	public virtual PosA? PosA
	{
		get
		{
			if (_PosAInited)
			{
				return _PosACache;
			}
			_PosAInited = true;
			if (FbInstance != null)
			{
				_PosACache = Aki.TDConfigMgr.Action.PosA.Create(FbInstance.PosA);
			}
			else
			{
				_PosACache = PocoInterface?.PosA;
			}
			return _PosACache;
		}
		set
		{
			GetOrCreatePoco().PosA = value;
			_PosAInited = false;
		}
	}

	private IPassengerTeleportConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPassengerTeleportConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPassengerTeleportConfig_SetValue());
	}

	public static IPassengerTeleportConfig Create(Aki.TDConfigMgr.Component.Fb.IPassengerTeleportConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPassengerTeleportConfig
		{
			FbInstance = instance
		};
	}

	public static IPassengerTeleportConfig CreateFromSetValue(IPassengerTeleportConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPassengerTeleportConfig
		{
			PocoInterface = value
		};
	}

	public IPassengerTeleportConfig_SetValue ToSetValue()
	{
		return new IPassengerTeleportConfig_SetValue
		{
			PosA = PosA
		};
	}
}
