using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableSplineMoveModel : ActionParams
{
	private IEnableSplineMoveModel Instance;

	private Aki.TDConfigMgr.Action.ISplineMoveConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.ISplineMoveConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadEnableSplineMoveModel_Config(Instance);
			return _ConfigCache;
		}
	}

	public static EnableSplineMoveModel Create(IEnableSplineMoveModel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableSplineMoveModel
		{
			Instance = instance.Value
		};
	}
}
