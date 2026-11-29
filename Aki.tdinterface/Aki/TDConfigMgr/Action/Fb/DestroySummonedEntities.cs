using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DestroySummonedEntities : ActionParams
{
	private IDestroySummonedEntities Instance;

	private IDestroySummonedVehicle? _DestroyEntitiesConfigCache;

	private bool _DestroyEntitiesConfigInited;

	public virtual IDestroySummonedVehicle DestroyEntitiesConfig
	{
		get
		{
			if (_DestroyEntitiesConfigInited)
			{
				return _DestroyEntitiesConfigCache;
			}
			_DestroyEntitiesConfigInited = true;
			_DestroyEntitiesConfigCache = IDestroySummonedVehicle.Create(Instance.DestroyEntitiesConfig);
			return _DestroyEntitiesConfigCache;
		}
	}

	public static DestroySummonedEntities Create(IDestroySummonedEntities? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DestroySummonedEntities
		{
			Instance = instance.Value
		};
	}
}
