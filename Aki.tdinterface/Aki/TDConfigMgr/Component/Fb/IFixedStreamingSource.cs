using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFixedStreamingSource : IStreamingSourceConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFixedStreamingSource Instance;

	private IStreamingSourceConfig? _StreamingSourceConfigCache;

	private bool _StreamingSourceConfigInited;

	public override EStreamingSourceMode Type => (EStreamingSourceMode)Instance.Type;

	public virtual IStreamingSourceConfig StreamingSourceConfig
	{
		get
		{
			if (_StreamingSourceConfigInited)
			{
				return _StreamingSourceConfigCache;
			}
			_StreamingSourceConfigInited = true;
			_StreamingSourceConfigCache = IStreamingSourceConfig.Create(Instance.StreamingSourceConfig);
			return _StreamingSourceConfigCache;
		}
	}

	public static IFixedStreamingSource Create(Aki.UniverseEditor.Interface.Fbs.Component.IFixedStreamingSource? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixedStreamingSource
		{
			Instance = instance.Value
		};
	}
}
