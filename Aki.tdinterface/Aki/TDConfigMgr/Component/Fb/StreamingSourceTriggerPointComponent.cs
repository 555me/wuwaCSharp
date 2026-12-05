using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class StreamingSourceTriggerPointComponent : IComponentBase
{
	private IStreamingSourceTriggerPointComponent Instance;

	private Aki.TDConfigMgr.Component.IStreamingSourceConfigBase _StreamingSourceCache;

	private bool _StreamingSourceInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int? Radius
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Radius;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IStreamingSourceConfigBase StreamingSource
	{
		get
		{
			if (_StreamingSourceInited)
			{
				return _StreamingSourceCache;
			}
			_StreamingSourceInited = true;
			_StreamingSourceCache = ComponentReadHelper.ReadStreamingSourceTriggerPointComponent_StreamingSource(Instance);
			return _StreamingSourceCache;
		}
	}

	public static StreamingSourceTriggerPointComponent Create(IStreamingSourceTriggerPointComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new StreamingSourceTriggerPointComponent
		{
			Instance = instance.Value
		};
	}
}
