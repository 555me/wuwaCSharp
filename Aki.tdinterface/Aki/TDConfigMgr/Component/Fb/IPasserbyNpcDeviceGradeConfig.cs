using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcDeviceGradeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcDeviceGradeConfig Instance;

	private IPasserbyNpcSpawnCountOverride? _SpawnCountOverrideCache;

	private bool _SpawnCountOverrideInited;

	public virtual IPasserbyNpcSpawnCountOverride? SpawnCountOverride
	{
		get
		{
			if (_SpawnCountOverrideInited)
			{
				return _SpawnCountOverrideCache;
			}
			_SpawnCountOverrideInited = true;
			_SpawnCountOverrideCache = IPasserbyNpcSpawnCountOverride.Create(Instance.SpawnCountOverride);
			return _SpawnCountOverrideCache;
		}
	}

	public static IPasserbyNpcDeviceGradeConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcDeviceGradeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcDeviceGradeConfig
		{
			Instance = instance.Value
		};
	}
}
