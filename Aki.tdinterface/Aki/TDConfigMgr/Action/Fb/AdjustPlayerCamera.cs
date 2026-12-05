using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AdjustPlayerCamera : ActionParams
{
	private IAdjustPlayerCamera Instance;

	private Aki.TDConfigMgr.Action.IAdjustPlayerCameraType _OptionCache;

	private bool _OptionInited;

	public virtual Aki.TDConfigMgr.Action.IAdjustPlayerCameraType Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ActionReadHelper.ReadAdjustPlayerCamera_Option(Instance);
			return _OptionCache;
		}
	}

	public static AdjustPlayerCamera Create(IAdjustPlayerCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AdjustPlayerCamera
		{
			Instance = instance.Value
		};
	}
}
