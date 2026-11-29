using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEnableSystemConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IEnableSystemConfig? FbInstance;

	protected IEnableSystemConfig_SetValue? PocoInterface;

	public virtual EEnableSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSystemType.GradingSystem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEnableSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableSystemConfig_SetValue());
	}

	public static IEnableSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IEnableSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IEnableSystemConfig CreateFromSetValue(IEnableSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableSystemConfig
		{
			PocoInterface = value
		};
	}

	public IEnableSystemConfig_SetValue ToSetValue()
	{
		return new IEnableSystemConfig_SetValue
		{
			Type = Type
		};
	}
}
