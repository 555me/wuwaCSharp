using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHoldCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHoldCfg Instance;

	private IHoldingTrackTarget? _TrackTargetCache;

	private bool _TrackTargetInited;

	public virtual IHoldingTrackTarget? TrackTarget
	{
		get
		{
			if (_TrackTargetInited)
			{
				return _TrackTargetCache;
			}
			_TrackTargetInited = true;
			_TrackTargetCache = IHoldingTrackTarget.Create(Instance.TrackTarget);
			return _TrackTargetCache;
		}
	}

	public static IHoldCfg Create(Aki.UniverseEditor.Interface.Fbs.Component.IHoldCfg? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHoldCfg
		{
			Instance = instance.Value
		};
	}
}
