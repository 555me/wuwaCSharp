using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterPerformConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterPerformConfig Instance;

	private IMonsterShowOnDeathEffect? _ShowOnDeathCache;

	private bool _ShowOnDeathInited;

	public virtual IMonsterShowOnDeathEffect? ShowOnDeath
	{
		get
		{
			if (_ShowOnDeathInited)
			{
				return _ShowOnDeathCache;
			}
			_ShowOnDeathInited = true;
			_ShowOnDeathCache = IMonsterShowOnDeathEffect.Create(Instance.ShowOnDeath);
			return _ShowOnDeathCache;
		}
	}

	public static IMonsterPerformConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterPerformConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterPerformConfig
		{
			Instance = instance.Value
		};
	}
}
