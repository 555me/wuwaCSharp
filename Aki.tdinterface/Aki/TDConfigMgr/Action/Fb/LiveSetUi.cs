using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class LiveSetUi : ActionParams
{
	private ILiveSetUi Instance;

	private Aki.TDConfigMgr.Action.ILiveUiConfig _UiConfigCache;

	private bool _UiConfigInited;

	public virtual Aki.TDConfigMgr.Action.ILiveUiConfig UiConfig
	{
		get
		{
			if (_UiConfigInited)
			{
				return _UiConfigCache;
			}
			_UiConfigInited = true;
			_UiConfigCache = ActionReadHelper.ReadLiveSetUi_UiConfig(Instance);
			return _UiConfigCache;
		}
	}

	public static LiveSetUi Create(ILiveSetUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LiveSetUi
		{
			Instance = instance.Value
		};
	}
}
