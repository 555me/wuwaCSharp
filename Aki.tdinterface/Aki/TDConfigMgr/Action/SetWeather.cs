using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetWeather : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetWeather? FbInstance;

	protected SetWeather_SetValue? PocoInterface;

	public virtual int WeatherId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WeatherId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WeatherId;
		}
		set
		{
			GetOrCreatePoco().WeatherId = value;
		}
	}

	public virtual List<int>? AreaIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaIds;
			}
			return PocoInterface?.AreaIds;
		}
		set
		{
			GetOrCreatePoco().AreaIds = value;
		}
	}

	private SetWeather_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetWeather 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetWeather_SetValue());
	}

	public static SetWeather Create(Aki.TDConfigMgr.Action.Fb.SetWeather? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetWeather
		{
			FbInstance = instance
		};
	}

	public static SetWeather CreateFromSetValue(SetWeather_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetWeather
		{
			PocoInterface = value
		};
	}

	public SetWeather_SetValue ToSetValue()
	{
		return new SetWeather_SetValue
		{
			WeatherId = WeatherId,
			AreaIds = AreaIds
		};
	}
}
