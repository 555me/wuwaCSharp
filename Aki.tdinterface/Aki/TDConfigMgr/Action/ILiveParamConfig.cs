using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveParamConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ILiveParamConfig? FbInstance;

	protected ILiveParamConfig_SetValue? PocoInterface;

	public virtual ELiveParamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveParamType.Heat;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILiveParamConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveParamConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveParamConfig_SetValue());
	}

	public static ILiveParamConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveParamConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveParamConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveParamConfig CreateFromSetValue(ILiveParamConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveParamConfig
		{
			PocoInterface = value
		};
	}

	public ILiveParamConfig_SetValue ToSetValue()
	{
		return new ILiveParamConfig_SetValue
		{
			Type = Type
		};
	}
}
