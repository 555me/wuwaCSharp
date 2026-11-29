using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWellStreamingRenderPointConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWellStreamingRenderPointConfig Instance;

	private IPortalRenderConfig? _TargetConfigCache;

	private bool _TargetConfigInited;

	private IRtSize? _RtSizeCache;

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
			_TargetConfigCache = IPortalRenderConfig.Create(Instance.TargetConfig);
			return _TargetConfigCache;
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
			_RtSizeCache = IRtSize.Create(Instance.RtSize);
			return _RtSizeCache;
		}
	}

	public virtual bool? IsRenderStreamingPointEntity
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsRenderStreamingPointEntity;
		}
	}

	public virtual string? RtRenderRefPosActorKey => Instance.RtRenderRefPosActorKey;

	public virtual string FallbackCubeMapTexturePath => Instance.FallbackCubeMapTexturePath;

	public static IWellStreamingRenderPointConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IWellStreamingRenderPointConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWellStreamingRenderPointConfig
		{
			Instance = instance.Value
		};
	}
}
