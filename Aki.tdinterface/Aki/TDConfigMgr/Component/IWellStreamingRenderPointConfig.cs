using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWellStreamingRenderPointConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IWellStreamingRenderPointConfig? FbInstance;

	protected IWellStreamingRenderPointConfig_SetValue? PocoInterface;

	private IPortalRenderConfig _TargetConfigCache;

	private bool _TargetConfigInited;

	private IRtSize _RtSizeCache;

	private bool _RtSizeInited;

	public virtual IPortalRenderConfig TargetConfig
	{
		get
		{
			if (_TargetConfigInited)
			{
				return _TargetConfigCache;
			}
			_TargetConfigInited = true;
			if (FbInstance != null)
			{
				_TargetConfigCache = IPortalRenderConfig.Create(FbInstance.TargetConfig);
			}
			else
			{
				_TargetConfigCache = PocoInterface?.TargetConfig;
			}
			return _TargetConfigCache;
		}
		set
		{
			GetOrCreatePoco().TargetConfig = value;
			_TargetConfigInited = false;
		}
	}

	public virtual IRtSize RtSize
	{
		get
		{
			if (_RtSizeInited)
			{
				return _RtSizeCache;
			}
			_RtSizeInited = true;
			if (FbInstance != null)
			{
				_RtSizeCache = IRtSize.Create(FbInstance.RtSize);
			}
			else
			{
				_RtSizeCache = PocoInterface?.RtSize;
			}
			return _RtSizeCache;
		}
		set
		{
			GetOrCreatePoco().RtSize = value;
			_RtSizeInited = false;
		}
	}

	public virtual bool? IsRenderStreamingPointEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRenderStreamingPointEntity;
			}
			return PocoInterface?.IsRenderStreamingPointEntity;
		}
		set
		{
			GetOrCreatePoco().IsRenderStreamingPointEntity = value;
		}
	}

	public virtual string? RtRenderRefPosActorKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RtRenderRefPosActorKey;
			}
			return PocoInterface?.RtRenderRefPosActorKey;
		}
		set
		{
			GetOrCreatePoco().RtRenderRefPosActorKey = value;
		}
	}

	public virtual string FallbackCubeMapTexturePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FallbackCubeMapTexturePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.FallbackCubeMapTexturePath;
		}
		set
		{
			GetOrCreatePoco().FallbackCubeMapTexturePath = value;
		}
	}

	private IWellStreamingRenderPointConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWellStreamingRenderPointConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWellStreamingRenderPointConfig_SetValue());
	}

	public static IWellStreamingRenderPointConfig Create(Aki.TDConfigMgr.Component.Fb.IWellStreamingRenderPointConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWellStreamingRenderPointConfig
		{
			FbInstance = instance
		};
	}

	public static IWellStreamingRenderPointConfig CreateFromSetValue(IWellStreamingRenderPointConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWellStreamingRenderPointConfig
		{
			PocoInterface = value
		};
	}

	public IWellStreamingRenderPointConfig_SetValue ToSetValue()
	{
		return new IWellStreamingRenderPointConfig_SetValue
		{
			TargetConfig = TargetConfig,
			RtSize = RtSize,
			IsRenderStreamingPointEntity = IsRenderStreamingPointEntity,
			RtRenderRefPosActorKey = RtRenderRefPosActorKey,
			FallbackCubeMapTexturePath = FallbackCubeMapTexturePath
		};
	}
}
