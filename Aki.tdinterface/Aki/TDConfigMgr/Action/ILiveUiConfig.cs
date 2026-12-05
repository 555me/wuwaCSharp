using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveUiConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ILiveUiConfig? FbInstance;

	protected ILiveUiConfig_SetValue? PocoInterface;

	public virtual ELiveUiType Type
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

	private ILiveUiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveUiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveUiConfig_SetValue());
	}

	public static ILiveUiConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveUiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveUiConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveUiConfig CreateFromSetValue(ILiveUiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveUiConfig
		{
			PocoInterface = value
		};
	}

	public ILiveUiConfig_SetValue ToSetValue()
	{
		return new ILiveUiConfig_SetValue
		{
			Type = Type
		};
	}
}
