using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeTimerUiConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IChangeTimerUiConfig? FbInstance;

	protected IChangeTimerUiConfig_SetValue? PocoInterface;

	public virtual EChangeTimerUiType UiType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiType;
			}
			if (PocoInterface == null)
			{
				return (EChangeTimerUiType)0;
			}
			return PocoInterface.UiType;
		}
		set
		{
			GetOrCreatePoco().UiType = value;
		}
	}

	private IChangeTimerUiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeTimerUiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeTimerUiConfig_SetValue());
	}

	public static IChangeTimerUiConfig Create(Aki.TDConfigMgr.Action.Fb.IChangeTimerUiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeTimerUiConfig
		{
			FbInstance = instance
		};
	}

	public static IChangeTimerUiConfig CreateFromSetValue(IChangeTimerUiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeTimerUiConfig
		{
			PocoInterface = value
		};
	}

	public IChangeTimerUiConfig_SetValue ToSetValue()
	{
		return new IChangeTimerUiConfig_SetValue
		{
			UiType = UiType
		};
	}
}
