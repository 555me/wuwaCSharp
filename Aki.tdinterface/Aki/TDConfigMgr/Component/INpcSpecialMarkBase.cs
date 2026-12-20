using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcSpecialMarkBase
{
	protected Aki.TDConfigMgr.Component.Fb.INpcSpecialMarkBase? FbInstance;

	protected INpcSpecialMarkBase_SetValue? PocoInterface;

	public virtual ESpecialNpcMarkType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialNpcMarkType.TrafficLight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INpcSpecialMarkBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new INpcSpecialMarkBase_SetValue());
	}

	public static INpcSpecialMarkBase Create(Aki.TDConfigMgr.Component.Fb.INpcSpecialMarkBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcSpecialMarkBase
		{
			FbInstance = instance
		};
	}

	public static INpcSpecialMarkBase CreateFromSetValue(INpcSpecialMarkBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcSpecialMarkBase
		{
			PocoInterface = value
		};
	}

	public INpcSpecialMarkBase_SetValue ToSetValue()
	{
		return new INpcSpecialMarkBase_SetValue
		{
			Type = Type
		};
	}
}
