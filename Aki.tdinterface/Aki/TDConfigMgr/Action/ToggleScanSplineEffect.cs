using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ToggleScanSplineEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ToggleScanSplineEffect? FbInstance;

	protected ToggleScanSplineEffect_SetValue? PocoInterface;

	public virtual ETraceSplineOptionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETraceSplineOptionType.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ToggleScanSplineEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ToggleScanSplineEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ToggleScanSplineEffect_SetValue());
	}

	public static ToggleScanSplineEffect Create(Aki.TDConfigMgr.Action.Fb.ToggleScanSplineEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ToggleScanSplineEffect
		{
			FbInstance = instance
		};
	}

	public static ToggleScanSplineEffect CreateFromSetValue(ToggleScanSplineEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ToggleScanSplineEffect
		{
			PocoInterface = value
		};
	}

	public ToggleScanSplineEffect_SetValue ToSetValue()
	{
		return new ToggleScanSplineEffect_SetValue
		{
			Type = Type
		};
	}
}
