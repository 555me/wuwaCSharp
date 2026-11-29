using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlotModeUiStyleBase
{
	protected Aki.TDConfigMgr.Action.Fb.IPlotModeUiStyleBase? FbInstance;

	protected IPlotModeUiStyleBase_SetValue? PocoInterface;

	public virtual EPlotModeUiStyleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlotModeUiStyleType.LevelD;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlotModeUiStyleBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlotModeUiStyleBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlotModeUiStyleBase_SetValue());
	}

	public static IPlotModeUiStyleBase Create(Aki.TDConfigMgr.Action.Fb.IPlotModeUiStyleBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlotModeUiStyleBase
		{
			FbInstance = instance
		};
	}

	public static IPlotModeUiStyleBase CreateFromSetValue(IPlotModeUiStyleBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlotModeUiStyleBase
		{
			PocoInterface = value
		};
	}

	public IPlotModeUiStyleBase_SetValue ToSetValue()
	{
		return new IPlotModeUiStyleBase_SetValue
		{
			Type = Type
		};
	}
}
