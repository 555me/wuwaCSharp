using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupFinishConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IGroupFinishConfig? FbInstance;

	protected IGroupFinishConfig_SetValue? PocoInterface;

	public virtual EGroupFinishConfig Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGroupFinishConfig.Silence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IGroupFinishConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupFinishConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupFinishConfig_SetValue());
	}

	public static IGroupFinishConfig Create(Aki.TDConfigMgr.Component.Fb.IGroupFinishConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupFinishConfig
		{
			FbInstance = instance
		};
	}

	public static IGroupFinishConfig CreateFromSetValue(IGroupFinishConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupFinishConfig
		{
			PocoInterface = value
		};
	}

	public IGroupFinishConfig_SetValue ToSetValue()
	{
		return new IGroupFinishConfig_SetValue
		{
			Type = Type
		};
	}
}
