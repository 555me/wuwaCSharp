using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveUiHideConfig : ILiveUiConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveUiHideConfig? FbInstance;

	protected new ILiveUiHideConfig_SetValue? PocoInterface;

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

	private ILiveUiHideConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveUiHideConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveUiHideConfig_SetValue());
	}

	public static ILiveUiHideConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveUiHideConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveUiHideConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveUiHideConfig CreateFromSetValue(ILiveUiHideConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveUiHideConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveUiHideConfig_SetValue ToSetValue()
	{
		return new ILiveUiHideConfig_SetValue
		{
			Type = Type
		};
	}
}
