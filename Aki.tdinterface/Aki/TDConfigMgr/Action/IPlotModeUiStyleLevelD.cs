using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlotModeUiStyleLevelD : IPlotModeUiStyleBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlotModeUiStyleLevelD? FbInstance;

	protected new IPlotModeUiStyleLevelD_SetValue? PocoInterface;

	public override EPlotModeUiStyleType Type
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

	public virtual IUiStyleBaseOfLevelD? UiStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiStyle;
			}
			return PocoInterface?.UiStyle;
		}
		set
		{
			GetOrCreatePoco().UiStyle = value;
		}
	}

	private IPlotModeUiStyleLevelD_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlotModeUiStyleLevelD 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlotModeUiStyleLevelD_SetValue());
	}

	public static IPlotModeUiStyleLevelD Create(Aki.TDConfigMgr.Action.Fb.IPlotModeUiStyleLevelD? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlotModeUiStyleLevelD
		{
			FbInstance = instance
		};
	}

	public static IPlotModeUiStyleLevelD CreateFromSetValue(IPlotModeUiStyleLevelD_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlotModeUiStyleLevelD
		{
			PocoInterface = value
		};
	}

	public new IPlotModeUiStyleLevelD_SetValue ToSetValue()
	{
		return new IPlotModeUiStyleLevelD_SetValue
		{
			Type = Type,
			UiStyle = UiStyle
		};
	}
}
