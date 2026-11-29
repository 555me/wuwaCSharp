using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SummonEntity : ActionParams
{
	private ISummonEntity Instance;

	private ISummonVehicle? _SummonEntityConfigCache;

	private bool _SummonEntityConfigInited;

	public virtual ISummonVehicle SummonEntityConfig
	{
		get
		{
			if (_SummonEntityConfigInited)
			{
				return _SummonEntityConfigCache;
			}
			_SummonEntityConfigInited = true;
			_SummonEntityConfigCache = ISummonVehicle.Create(Instance.SummonEntityConfig);
			return _SummonEntityConfigCache;
		}
	}

	public static SummonEntity Create(ISummonEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SummonEntity
		{
			Instance = instance.Value
		};
	}
}
