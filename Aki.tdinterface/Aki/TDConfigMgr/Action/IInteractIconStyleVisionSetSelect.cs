using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractIconStyleVisionSetSelect : IInteractIconStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.IInteractIconStyleVisionSetSelect? FbInstance;

	protected new IInteractIconStyleVisionSetSelect_SetValue? PocoInterface;

	public override EInteractIconStyleType Type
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

	private IInteractIconStyleVisionSetSelect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IInteractIconStyleVisionSetSelect_SetValue());
	}

	public static IInteractIconStyleVisionSetSelect Create(Aki.TDConfigMgr.Action.Fb.IInteractIconStyleVisionSetSelect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractIconStyleVisionSetSelect
		{
			FbInstance = instance
		};
	}

	public static IInteractIconStyleVisionSetSelect CreateFromSetValue(IInteractIconStyleVisionSetSelect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractIconStyleVisionSetSelect
		{
			PocoInterface = value
		};
	}

	public new IInteractIconStyleVisionSetSelect_SetValue ToSetValue()
	{
		return new IInteractIconStyleVisionSetSelect_SetValue
		{
			Type = Type
		};
	}
}
