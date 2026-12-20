using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallChannelStyle
{
	protected Aki.TDConfigMgr.Component.Fb.IAirWallChannelStyle? FbInstance;

	protected IAirWallChannelStyle_SetValue? PocoInterface;

	public virtual EAirWallChannelStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAirWallChannelStyle.CirclePipe;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAirWallChannelStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallChannelStyle_SetValue());
	}

	public static IAirWallChannelStyle Create(Aki.TDConfigMgr.Component.Fb.IAirWallChannelStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallChannelStyle
		{
			FbInstance = instance
		};
	}

	public static IAirWallChannelStyle CreateFromSetValue(IAirWallChannelStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallChannelStyle
		{
			PocoInterface = value
		};
	}

	public IAirWallChannelStyle_SetValue ToSetValue()
	{
		return new IAirWallChannelStyle_SetValue
		{
			Type = Type
		};
	}
}
