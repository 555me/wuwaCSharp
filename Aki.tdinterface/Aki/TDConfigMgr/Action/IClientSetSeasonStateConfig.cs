using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientSetSeasonStateConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IClientSetSeasonStateConfig? FbInstance;

	protected IClientSetSeasonStateConfig_SetValue? PocoInterface;

	public virtual EClientSetSeasonStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientSetSeasonStateType.SwitchSeason;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientSetSeasonStateConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientSetSeasonStateConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientSetSeasonStateConfig_SetValue());
	}

	public static IClientSetSeasonStateConfig Create(Aki.TDConfigMgr.Action.Fb.IClientSetSeasonStateConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientSetSeasonStateConfig
		{
			FbInstance = instance
		};
	}

	public static IClientSetSeasonStateConfig CreateFromSetValue(IClientSetSeasonStateConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientSetSeasonStateConfig
		{
			PocoInterface = value
		};
	}

	public IClientSetSeasonStateConfig_SetValue ToSetValue()
	{
		return new IClientSetSeasonStateConfig_SetValue
		{
			Type = Type
		};
	}
}
