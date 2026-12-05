using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWellStreamingRenderSelfConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IWellStreamingRenderSelfConfig? FbInstance;

	protected IWellStreamingRenderSelfConfig_SetValue? PocoInterface;

	public virtual string RtActorRefKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RtActorRefKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RtActorRefKey;
		}
		set
		{
			GetOrCreatePoco().RtActorRefKey = value;
		}
	}

	public virtual string FallbackCubeMapKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FallbackCubeMapKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.FallbackCubeMapKey;
		}
		set
		{
			GetOrCreatePoco().FallbackCubeMapKey = value;
		}
	}

	private IWellStreamingRenderSelfConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWellStreamingRenderSelfConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWellStreamingRenderSelfConfig_SetValue());
	}

	public static IWellStreamingRenderSelfConfig Create(Aki.TDConfigMgr.Component.Fb.IWellStreamingRenderSelfConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWellStreamingRenderSelfConfig
		{
			FbInstance = instance
		};
	}

	public static IWellStreamingRenderSelfConfig CreateFromSetValue(IWellStreamingRenderSelfConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWellStreamingRenderSelfConfig
		{
			PocoInterface = value
		};
	}

	public IWellStreamingRenderSelfConfig_SetValue ToSetValue()
	{
		return new IWellStreamingRenderSelfConfig_SetValue
		{
			RtActorRefKey = RtActorRefKey,
			FallbackCubeMapKey = FallbackCubeMapKey
		};
	}
}
