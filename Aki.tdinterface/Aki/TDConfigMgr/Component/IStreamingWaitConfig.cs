using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStreamingWaitConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IStreamingWaitConfig? FbInstance;

	protected IStreamingWaitConfig_SetValue? PocoInterface;

	public virtual float MinWaitStreamDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinWaitStreamDuration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinWaitStreamDuration;
		}
		set
		{
			GetOrCreatePoco().MinWaitStreamDuration = value;
		}
	}

	public virtual float MaxWaitStreamDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxWaitStreamDuration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxWaitStreamDuration;
		}
		set
		{
			GetOrCreatePoco().MaxWaitStreamDuration = value;
		}
	}

	private IStreamingWaitConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStreamingWaitConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStreamingWaitConfig_SetValue());
	}

	public static IStreamingWaitConfig Create(Aki.TDConfigMgr.Component.Fb.IStreamingWaitConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStreamingWaitConfig
		{
			FbInstance = instance
		};
	}

	public static IStreamingWaitConfig CreateFromSetValue(IStreamingWaitConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStreamingWaitConfig
		{
			PocoInterface = value
		};
	}

	public IStreamingWaitConfig_SetValue ToSetValue()
	{
		return new IStreamingWaitConfig_SetValue
		{
			MinWaitStreamDuration = MinWaitStreamDuration,
			MaxWaitStreamDuration = MaxWaitStreamDuration
		};
	}
}
