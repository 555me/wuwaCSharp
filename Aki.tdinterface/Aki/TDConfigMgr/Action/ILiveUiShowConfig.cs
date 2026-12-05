using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveUiShowConfig : ILiveUiConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveUiShowConfig? FbInstance;

	protected new ILiveUiShowConfig_SetValue? PocoInterface;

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

	private ILiveUiShowConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveUiShowConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveUiShowConfig_SetValue());
	}

	public static ILiveUiShowConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveUiShowConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveUiShowConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveUiShowConfig CreateFromSetValue(ILiveUiShowConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveUiShowConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveUiShowConfig_SetValue ToSetValue()
	{
		return new ILiveUiShowConfig_SetValue
		{
			Type = Type
		};
	}
}
