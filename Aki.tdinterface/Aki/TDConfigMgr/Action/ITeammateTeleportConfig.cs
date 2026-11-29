using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeammateTeleportConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ITeammateTeleportConfig? FbInstance;

	protected ITeammateTeleportConfig_SetValue? PocoInterface;

	public virtual ETeammateTeleportType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeammateTeleportType.TelePortAfterTimeOut;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITeammateTeleportConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeammateTeleportConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeammateTeleportConfig_SetValue());
	}

	public static ITeammateTeleportConfig Create(Aki.TDConfigMgr.Action.Fb.ITeammateTeleportConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeammateTeleportConfig
		{
			FbInstance = instance
		};
	}

	public static ITeammateTeleportConfig CreateFromSetValue(ITeammateTeleportConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeammateTeleportConfig
		{
			PocoInterface = value
		};
	}

	public ITeammateTeleportConfig_SetValue ToSetValue()
	{
		return new ITeammateTeleportConfig_SetValue
		{
			Type = Type
		};
	}
}
