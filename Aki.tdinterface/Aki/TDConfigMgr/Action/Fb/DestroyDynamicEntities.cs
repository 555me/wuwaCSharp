using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DestroyDynamicEntities : ActionParams
{
	private IDestroyDynamicEntities Instance;

	private IDestroyVisionDisplay? _DestroyEntitiesConfigCache;

	private bool _DestroyEntitiesConfigInited;

	public virtual IDestroyVisionDisplay DestroyEntitiesConfig
	{
		get
		{
			if (_DestroyEntitiesConfigInited)
			{
				return _DestroyEntitiesConfigCache;
			}
			_DestroyEntitiesConfigInited = true;
			_DestroyEntitiesConfigCache = IDestroyVisionDisplay.Create(Instance.DestroyEntitiesConfig);
			return _DestroyEntitiesConfigCache;
		}
	}

	public static DestroyDynamicEntities Create(IDestroyDynamicEntities? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DestroyDynamicEntities
		{
			Instance = instance.Value
		};
	}
}
