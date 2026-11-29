using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class OpenSimpleGameplay : ActionParams
{
	private IOpenSimpleGameplay Instance;

	private Aki.TDConfigMgr.Action.IUiGame _GameplayConfigCache;

	private bool _GameplayConfigInited;

	public virtual Aki.TDConfigMgr.Action.IUiGame GameplayConfig
	{
		get
		{
			if (_GameplayConfigInited)
			{
				return _GameplayConfigCache;
			}
			_GameplayConfigInited = true;
			_GameplayConfigCache = ActionReadHelper.ReadOpenSimpleGameplay_GameplayConfig(Instance);
			return _GameplayConfigCache;
		}
	}

	public virtual string? FinishSendSelfEvent => Instance.FinishSendSelfEvent;

	public virtual string? FailSendSelfEvent => Instance.FailSendSelfEvent;

	public static OpenSimpleGameplay Create(IOpenSimpleGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new OpenSimpleGameplay
		{
			Instance = instance.Value
		};
	}
}
