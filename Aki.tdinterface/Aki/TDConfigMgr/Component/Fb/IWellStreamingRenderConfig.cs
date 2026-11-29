using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWellStreamingRenderConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWellStreamingRenderConfig Instance;

	private IWellStreamingRenderSelfConfig? _SelfConfigCache;

	private bool _SelfConfigInited;

	private IWellStreamingRenderPointConfig? _AsStreamPointConfigCache;

	private bool _AsStreamPointConfigInited;

	public virtual IWellStreamingRenderSelfConfig SelfConfig
	{
		get
		{
			if (_SelfConfigInited)
			{
				return _SelfConfigCache;
			}
			_SelfConfigInited = true;
			_SelfConfigCache = IWellStreamingRenderSelfConfig.Create(Instance.SelfConfig);
			return _SelfConfigCache;
		}
	}

	public virtual IWellStreamingRenderPointConfig AsStreamPointConfig
	{
		get
		{
			if (_AsStreamPointConfigInited)
			{
				return _AsStreamPointConfigCache;
			}
			_AsStreamPointConfigInited = true;
			_AsStreamPointConfigCache = IWellStreamingRenderPointConfig.Create(Instance.AsStreamPointConfig);
			return _AsStreamPointConfigCache;
		}
	}

	public static IWellStreamingRenderConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IWellStreamingRenderConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWellStreamingRenderConfig
		{
			Instance = instance.Value
		};
	}
}
