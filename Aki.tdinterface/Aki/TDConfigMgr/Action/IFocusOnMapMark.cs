using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFocusOnMapMark
{
	protected Aki.TDConfigMgr.Action.Fb.IFocusOnMapMark? FbInstance;

	protected IFocusOnMapMark_SetValue? PocoInterface;

	public virtual EMapMarkType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMapMarkType.Custom;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFocusOnMapMark_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IFocusOnMapMark_SetValue());
	}

	public static IFocusOnMapMark Create(Aki.TDConfigMgr.Action.Fb.IFocusOnMapMark? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFocusOnMapMark
		{
			FbInstance = instance
		};
	}

	public static IFocusOnMapMark CreateFromSetValue(IFocusOnMapMark_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFocusOnMapMark
		{
			PocoInterface = value
		};
	}

	public IFocusOnMapMark_SetValue ToSetValue()
	{
		return new IFocusOnMapMark_SetValue
		{
			Type = Type
		};
	}
}
