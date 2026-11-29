using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveUiPauseConfig : ILiveUiConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveUiPauseConfig? FbInstance;

	protected new ILiveUiPauseConfig_SetValue? PocoInterface;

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

	private ILiveUiPauseConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveUiPauseConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveUiPauseConfig_SetValue());
	}

	public static ILiveUiPauseConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveUiPauseConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveUiPauseConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveUiPauseConfig CreateFromSetValue(ILiveUiPauseConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveUiPauseConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveUiPauseConfig_SetValue ToSetValue()
	{
		return new ILiveUiPauseConfig_SetValue
		{
			Type = Type
		};
	}
}
