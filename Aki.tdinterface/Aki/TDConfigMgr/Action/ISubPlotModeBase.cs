using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubPlotModeBase
{
	protected Aki.TDConfigMgr.Action.Fb.ISubPlotModeBase? FbInstance;

	protected ISubPlotModeBase_SetValue? PocoInterface;

	public virtual ESubPlotModeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubPlotModeType.PromptWithProfilePic;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISubPlotModeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubPlotModeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubPlotModeBase_SetValue());
	}

	public static ISubPlotModeBase Create(Aki.TDConfigMgr.Action.Fb.ISubPlotModeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubPlotModeBase
		{
			FbInstance = instance
		};
	}

	public static ISubPlotModeBase CreateFromSetValue(ISubPlotModeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubPlotModeBase
		{
			PocoInterface = value
		};
	}

	public ISubPlotModeBase_SetValue ToSetValue()
	{
		return new ISubPlotModeBase_SetValue
		{
			Type = Type
		};
	}
}
