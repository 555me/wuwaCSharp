using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConditionalStreamingSource : IStreamingSourceConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConditionalStreamingSource Instance;

	private List<IConditionalStreamingSourceConfig> _StreamingSourceConfigsCache;

	private bool _StreamingSourceConfigsInited;

	public override EStreamingSourceMode Type => (EStreamingSourceMode)Instance.Type;

	public virtual List<IConditionalStreamingSourceConfig> StreamingSourceConfigs
	{
		get
		{
			if (_StreamingSourceConfigsInited)
			{
				return _StreamingSourceConfigsCache;
			}
			_StreamingSourceConfigsInited = true;
			int streamingSourceConfigsLength = Instance.StreamingSourceConfigsLength;
			_StreamingSourceConfigsCache = new List<IConditionalStreamingSourceConfig>(streamingSourceConfigsLength);
			for (int i = 0; i < streamingSourceConfigsLength; i++)
			{
				_StreamingSourceConfigsCache.Add(IConditionalStreamingSourceConfig.Create(Instance.StreamingSourceConfigs(i)));
			}
			return _StreamingSourceConfigsCache;
		}
	}

	public static IConditionalStreamingSource Create(Aki.UniverseEditor.Interface.Fbs.Component.IConditionalStreamingSource? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConditionalStreamingSource
		{
			Instance = instance.Value
		};
	}
}
