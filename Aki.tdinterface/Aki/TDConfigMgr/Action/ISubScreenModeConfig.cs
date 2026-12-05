using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenModeConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISubScreenModeConfig? FbInstance;

	protected ISubScreenModeConfig_SetValue? PocoInterface;

	public virtual ESubScreenOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubScreenOperationType.Init;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISubScreenModeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubScreenModeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreenModeConfig_SetValue());
	}

	public static ISubScreenModeConfig Create(Aki.TDConfigMgr.Action.Fb.ISubScreenModeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreenModeConfig
		{
			FbInstance = instance
		};
	}

	public static ISubScreenModeConfig CreateFromSetValue(ISubScreenModeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreenModeConfig
		{
			PocoInterface = value
		};
	}

	public ISubScreenModeConfig_SetValue ToSetValue()
	{
		return new ISubScreenModeConfig_SetValue
		{
			Type = Type
		};
	}
}
