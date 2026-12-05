using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemAutoPlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemAutoPlayConfig Instance;

	private ITalkItemDisableAutoSelectOptionGroup? _DisableAutoSelectOptionGroupCache;

	private bool _DisableAutoSelectOptionGroupInited;

	public virtual ITalkItemDisableAutoSelectOptionGroup? DisableAutoSelectOptionGroup
	{
		get
		{
			if (_DisableAutoSelectOptionGroupInited)
			{
				return _DisableAutoSelectOptionGroupCache;
			}
			_DisableAutoSelectOptionGroupInited = true;
			_DisableAutoSelectOptionGroupCache = ITalkItemDisableAutoSelectOptionGroup.Create(Instance.DisableAutoSelectOptionGroup);
			return _DisableAutoSelectOptionGroupCache;
		}
	}

	public static ITalkItemAutoPlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemAutoPlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemAutoPlayConfig
		{
			Instance = instance.Value
		};
	}
}
