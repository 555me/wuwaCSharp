using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableNearbyTracking : ActionParams
{
	private IEnableNearbyTracking Instance;

	private Aki.TDConfigMgr.Action.IControlTrackingType _ControlTypeCache;

	private bool _ControlTypeInited;

	public virtual bool IsEnable => Instance.IsEnable;

	public virtual Aki.TDConfigMgr.Action.IControlTrackingType ControlType
	{
		get
		{
			if (_ControlTypeInited)
			{
				return _ControlTypeCache;
			}
			_ControlTypeInited = true;
			_ControlTypeCache = ActionReadHelper.ReadEnableNearbyTracking_ControlType(Instance);
			return _ControlTypeCache;
		}
	}

	public static EnableNearbyTracking Create(IEnableNearbyTracking? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableNearbyTracking
		{
			Instance = instance.Value
		};
	}
}
