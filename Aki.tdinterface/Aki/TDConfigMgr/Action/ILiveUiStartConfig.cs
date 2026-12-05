using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveUiStartConfig : ILiveUiConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveUiStartConfig? FbInstance;

	protected new ILiveUiStartConfig_SetValue? PocoInterface;

	public override ELiveUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveUiType.Start;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILiveUiStartConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveUiStartConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveUiStartConfig_SetValue());
	}

	public static ILiveUiStartConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveUiStartConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveUiStartConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveUiStartConfig CreateFromSetValue(ILiveUiStartConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveUiStartConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveUiStartConfig_SetValue ToSetValue()
	{
		return new ILiveUiStartConfig_SetValue
		{
			Type = Type
		};
	}
}
