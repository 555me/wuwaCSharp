using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStreamingSourceConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IStreamingSourceConfig? FbInstance;

	protected IStreamingSourceConfig_SetValue? PocoInterface;

	public virtual int StreamingSourceTargetEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StreamingSourceTargetEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StreamingSourceTargetEntityId;
		}
		set
		{
			GetOrCreatePoco().StreamingSourceTargetEntityId = value;
		}
	}

	public virtual bool? IsNoRenderStreaming
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNoRenderStreaming;
			}
			return PocoInterface?.IsNoRenderStreaming;
		}
		set
		{
			GetOrCreatePoco().IsNoRenderStreaming = value;
		}
	}

	private IStreamingSourceConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStreamingSourceConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStreamingSourceConfig_SetValue());
	}

	public static IStreamingSourceConfig Create(Aki.TDConfigMgr.Component.Fb.IStreamingSourceConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStreamingSourceConfig
		{
			FbInstance = instance
		};
	}

	public static IStreamingSourceConfig CreateFromSetValue(IStreamingSourceConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStreamingSourceConfig
		{
			PocoInterface = value
		};
	}

	public IStreamingSourceConfig_SetValue ToSetValue()
	{
		return new IStreamingSourceConfig_SetValue
		{
			StreamingSourceTargetEntityId = StreamingSourceTargetEntityId,
			IsNoRenderStreaming = IsNoRenderStreaming
		};
	}
}
