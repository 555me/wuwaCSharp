using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ModifySceneUiSubtitle : ActionParams
{
	private IModifySceneUiSubtitle Instance;

	private Aki.TDConfigMgr.Action.ISceneUiSubtitleOperationBase _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.ISceneUiSubtitleOperationBase Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadModifySceneUiSubtitle_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ModifySceneUiSubtitle Create(IModifySceneUiSubtitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ModifySceneUiSubtitle
		{
			Instance = instance.Value
		};
	}
}
