using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConnectorPathAdvanceVasePlantVisual : IConnectorPathAdvanceVisual
{
	protected new Aki.TDConfigMgr.Component.Fb.IConnectorPathAdvanceVasePlantVisual? FbInstance;

	protected new IConnectorPathAdvanceVasePlantVisual_SetValue? PocoInterface;

	public override EConnectorPathAdvanceVisualType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EConnectorPathAdvanceVisualType.VasePlant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float? ScatterWidth
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScatterWidth;
			}
			return PocoInterface?.ScatterWidth;
		}
		set
		{
			GetOrCreatePoco().ScatterWidth = value;
		}
	}

	public virtual float? ScatterDensity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScatterDensity;
			}
			return PocoInterface?.ScatterDensity;
		}
		set
		{
			GetOrCreatePoco().ScatterDensity = value;
		}
	}

	public virtual float? Scale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Scale;
			}
			return PocoInterface?.Scale;
		}
		set
		{
			GetOrCreatePoco().Scale = value;
		}
	}

	public virtual bool? SnapToSurface
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SnapToSurface;
			}
			return PocoInterface?.SnapToSurface;
		}
		set
		{
			GetOrCreatePoco().SnapToSurface = value;
		}
	}

	public virtual List<string>? PathRtList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PathRtList;
			}
			return PocoInterface?.PathRtList;
		}
		set
		{
			GetOrCreatePoco().PathRtList = value;
		}
	}

	private IConnectorPathAdvanceVasePlantVisual_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConnectorPathAdvanceVasePlantVisual 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConnectorPathAdvanceVasePlantVisual_SetValue());
	}

	public static IConnectorPathAdvanceVasePlantVisual Create(Aki.TDConfigMgr.Component.Fb.IConnectorPathAdvanceVasePlantVisual? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConnectorPathAdvanceVasePlantVisual
		{
			FbInstance = instance
		};
	}

	public static IConnectorPathAdvanceVasePlantVisual CreateFromSetValue(IConnectorPathAdvanceVasePlantVisual_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConnectorPathAdvanceVasePlantVisual
		{
			PocoInterface = value
		};
	}

	public new IConnectorPathAdvanceVasePlantVisual_SetValue ToSetValue()
	{
		return new IConnectorPathAdvanceVasePlantVisual_SetValue
		{
			Type = Type,
			ScatterWidth = ScatterWidth,
			ScatterDensity = ScatterDensity,
			Scale = Scale,
			SnapToSurface = SnapToSurface,
			PathRtList = PathRtList
		};
	}
}
