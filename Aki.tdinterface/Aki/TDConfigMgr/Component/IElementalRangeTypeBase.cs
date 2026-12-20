using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IElementalRangeTypeBase
{
	protected Aki.TDConfigMgr.Component.Fb.IElementalRangeTypeBase? FbInstance;

	protected IElementalRangeTypeBase_SetValue? PocoInterface;

	public virtual EElementalRangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EElementalRangeType.BaseShape;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IElementalRangeTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IElementalRangeTypeBase_SetValue());
	}

	public static IElementalRangeTypeBase Create(Aki.TDConfigMgr.Component.Fb.IElementalRangeTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IElementalRangeTypeBase
		{
			FbInstance = instance
		};
	}

	public static IElementalRangeTypeBase CreateFromSetValue(IElementalRangeTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IElementalRangeTypeBase
		{
			PocoInterface = value
		};
	}

	public IElementalRangeTypeBase_SetValue ToSetValue()
	{
		return new IElementalRangeTypeBase_SetValue
		{
			Type = Type
		};
	}
}
