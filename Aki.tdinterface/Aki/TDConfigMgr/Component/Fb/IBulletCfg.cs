using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBulletCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBulletCfg Instance;

	private List<Aki.TDConfigMgr.Component.IBulletCreateCondition> _CreateConditionsCache;

	private bool _CreateConditionsInited;

	public virtual List<Aki.TDConfigMgr.Component.IBulletCreateCondition> CreateConditions
	{
		get
		{
			if (_CreateConditionsInited)
			{
				return _CreateConditionsCache;
			}
			_CreateConditionsInited = true;
			_CreateConditionsCache = ComponentReadHelper.ReadIBulletCfg_CreateConditions(Instance);
			return _CreateConditionsCache;
		}
	}

	public static IBulletCfg Create(Aki.UniverseEditor.Interface.Fbs.Component.IBulletCfg? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBulletCfg
		{
			Instance = instance.Value
		};
	}
}
