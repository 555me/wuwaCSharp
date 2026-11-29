using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ElementalWellComponent : IComponentBase
{
	private IElementalWellComponent Instance;

	private IWellStreamingRenderConfig? _StreamingRenderConfigCache;

	private bool _StreamingRenderConfigInited;

	private IStreamingWaitConfig? _StreamWaitConfigCache;

	private bool _StreamWaitConfigInited;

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

	public virtual EElementalWellEntryType WellType => (EElementalWellEntryType)Instance.WellType;

	public virtual IWellStreamingRenderConfig StreamingRenderConfig
	{
		get
		{
			if (_StreamingRenderConfigInited)
			{
				return _StreamingRenderConfigCache;
			}
			_StreamingRenderConfigInited = true;
			_StreamingRenderConfigCache = IWellStreamingRenderConfig.Create(Instance.StreamingRenderConfig);
			return _StreamingRenderConfigCache;
		}
	}

	public virtual IStreamingWaitConfig StreamWaitConfig
	{
		get
		{
			if (_StreamWaitConfigInited)
			{
				return _StreamWaitConfigCache;
			}
			_StreamWaitConfigInited = true;
			_StreamWaitConfigCache = IStreamingWaitConfig.Create(Instance.StreamWaitConfig);
			return _StreamWaitConfigCache;
		}
	}

	public virtual string? StreamingFinishedToState => Instance.StreamingFinishedToState;

	public virtual string? LeaveRangeToState => Instance.LeaveRangeToState;

	public virtual string? PrefabBindPointKey => Instance.PrefabBindPointKey;

	public static ElementalWellComponent Create(IElementalWellComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ElementalWellComponent
		{
			Instance = instance.Value
		};
	}
}
