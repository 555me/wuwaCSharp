using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDestroyCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDestroyCfg Instance;

	private List<Aki.TDConfigMgr.Component.ITeleControlDestroyCondition> _ConditionsCache;

	private bool _ConditionsInited;

	public virtual List<Aki.TDConfigMgr.Component.ITeleControlDestroyCondition> Conditions
	{
		get
		{
			if (_ConditionsInited)
			{
				return _ConditionsCache;
			}
			_ConditionsInited = true;
			_ConditionsCache = ComponentReadHelper.ReadIDestroyCfg_Conditions(Instance);
			return _ConditionsCache;
		}
	}

	public virtual bool? StopPhysicAfterDestroyed
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StopPhysicAfterDestroyed;
		}
	}

	public static IDestroyCfg Create(Aki.UniverseEditor.Interface.Fbs.Component.IDestroyCfg? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDestroyCfg
		{
			Instance = instance.Value
		};
	}
}
