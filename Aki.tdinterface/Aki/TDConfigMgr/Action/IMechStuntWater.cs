using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechStuntWater : IMechStuntConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechStuntWater? FbInstance;

	protected new IMechStuntWater_SetValue? PocoInterface;

	public override EMechStuntType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMechStuntType.Dive;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMechStuntWater_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMechStuntWater_SetValue());
	}

	public static IMechStuntWater Create(Aki.TDConfigMgr.Action.Fb.IMechStuntWater? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechStuntWater
		{
			FbInstance = instance
		};
	}

	public static IMechStuntWater CreateFromSetValue(IMechStuntWater_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechStuntWater
		{
			PocoInterface = value
		};
	}

	public new IMechStuntWater_SetValue ToSetValue()
	{
		return new IMechStuntWater_SetValue
		{
			Type = Type
		};
	}
}
