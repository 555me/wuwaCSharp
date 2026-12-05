using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientTeleportConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IClientTeleportConfig? FbInstance;

	protected IClientTeleportConfig_SetValue? PocoInterface;

	public virtual EClientTeleportType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientTeleportType.RelativeEntityPos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientTeleportConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientTeleportConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientTeleportConfig_SetValue());
	}

	public static IClientTeleportConfig Create(Aki.TDConfigMgr.Action.Fb.IClientTeleportConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientTeleportConfig
		{
			FbInstance = instance
		};
	}

	public static IClientTeleportConfig CreateFromSetValue(IClientTeleportConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientTeleportConfig
		{
			PocoInterface = value
		};
	}

	public IClientTeleportConfig_SetValue ToSetValue()
	{
		return new IClientTeleportConfig_SetValue
		{
			Type = Type
		};
	}
}
