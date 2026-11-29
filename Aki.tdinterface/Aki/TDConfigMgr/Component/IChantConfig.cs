using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IChantConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IChantConfig? FbInstance;

	protected IChantConfig_SetValue? PocoInterface;

	public virtual int ChantTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChantTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ChantTime;
		}
		set
		{
			GetOrCreatePoco().ChantTime = value;
		}
	}

	public virtual string ChantCameraShake
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChantCameraShake;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ChantCameraShake;
		}
		set
		{
			GetOrCreatePoco().ChantCameraShake = value;
		}
	}

	public virtual string ChantCameraStateTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChantCameraStateTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ChantCameraStateTag;
		}
		set
		{
			GetOrCreatePoco().ChantCameraStateTag = value;
		}
	}

	private IChantConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChantConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChantConfig_SetValue());
	}

	public static IChantConfig Create(Aki.TDConfigMgr.Component.Fb.IChantConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChantConfig
		{
			FbInstance = instance
		};
	}

	public static IChantConfig CreateFromSetValue(IChantConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChantConfig
		{
			PocoInterface = value
		};
	}

	public IChantConfig_SetValue ToSetValue()
	{
		return new IChantConfig_SetValue
		{
			ChantTime = ChantTime,
			ChantCameraShake = ChantCameraShake,
			ChantCameraStateTag = ChantCameraStateTag
		};
	}
}
