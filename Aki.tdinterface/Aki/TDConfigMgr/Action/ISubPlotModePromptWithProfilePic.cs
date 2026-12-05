using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubPlotModePromptWithProfilePic : ISubPlotModeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubPlotModePromptWithProfilePic? FbInstance;

	protected new ISubPlotModePromptWithProfilePic_SetValue? PocoInterface;

	public override ESubPlotModeType Type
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

	private ISubPlotModePromptWithProfilePic_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubPlotModePromptWithProfilePic 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubPlotModePromptWithProfilePic_SetValue());
	}

	public static ISubPlotModePromptWithProfilePic Create(Aki.TDConfigMgr.Action.Fb.ISubPlotModePromptWithProfilePic? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubPlotModePromptWithProfilePic
		{
			FbInstance = instance
		};
	}

	public static ISubPlotModePromptWithProfilePic CreateFromSetValue(ISubPlotModePromptWithProfilePic_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubPlotModePromptWithProfilePic
		{
			PocoInterface = value
		};
	}

	public new ISubPlotModePromptWithProfilePic_SetValue ToSetValue()
	{
		return new ISubPlotModePromptWithProfilePic_SetValue
		{
			Type = Type
		};
	}
}
