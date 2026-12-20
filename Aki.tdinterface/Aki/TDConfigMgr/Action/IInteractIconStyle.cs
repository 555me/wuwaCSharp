using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractIconStyle
{
	protected Aki.TDConfigMgr.Action.Fb.IInteractIconStyle? FbInstance;

	protected IInteractIconStyle_SetValue? PocoInterface;

	public virtual EInteractIconStyleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractIconStyleType.VisionSetSelect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractIconStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IInteractIconStyle_SetValue());
	}

	public static IInteractIconStyle Create(Aki.TDConfigMgr.Action.Fb.IInteractIconStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractIconStyle
		{
			FbInstance = instance
		};
	}

	public static IInteractIconStyle CreateFromSetValue(IInteractIconStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractIconStyle
		{
			PocoInterface = value
		};
	}

	public IInteractIconStyle_SetValue ToSetValue()
	{
		return new IInteractIconStyle_SetValue
		{
			Type = Type
		};
	}
}
