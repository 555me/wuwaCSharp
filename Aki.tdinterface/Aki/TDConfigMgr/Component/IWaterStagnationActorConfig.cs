using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWaterStagnationActorConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IWaterStagnationActorConfig? FbInstance;

	protected IWaterStagnationActorConfig_SetValue? PocoInterface;

	public virtual int SeqRefEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SeqRefEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SeqRefEntity;
		}
		set
		{
			GetOrCreatePoco().SeqRefEntity = value;
		}
	}

	private IWaterStagnationActorConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWaterStagnationActorConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWaterStagnationActorConfig_SetValue());
	}

	public static IWaterStagnationActorConfig Create(Aki.TDConfigMgr.Component.Fb.IWaterStagnationActorConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWaterStagnationActorConfig
		{
			FbInstance = instance
		};
	}

	public static IWaterStagnationActorConfig CreateFromSetValue(IWaterStagnationActorConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWaterStagnationActorConfig
		{
			PocoInterface = value
		};
	}

	public IWaterStagnationActorConfig_SetValue ToSetValue()
	{
		return new IWaterStagnationActorConfig_SetValue
		{
			SeqRefEntity = SeqRefEntity
		};
	}
}
