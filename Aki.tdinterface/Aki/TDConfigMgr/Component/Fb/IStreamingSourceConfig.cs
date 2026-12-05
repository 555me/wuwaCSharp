using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStreamingSourceConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStreamingSourceConfig Instance;

	public virtual int StreamingSourceTargetEntityId => Instance.StreamingSourceTargetEntityId;

	public virtual bool? IsNoRenderStreaming
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsNoRenderStreaming;
		}
	}

	public static IStreamingSourceConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IStreamingSourceConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStreamingSourceConfig
		{
			Instance = instance.Value
		};
	}
}
