using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcStandbyShowMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcStandbyShowMode Instance;

	private List<INpcLookAtConfig>? _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	public virtual ENpcStandbyShowMode Type => (ENpcStandbyShowMode)Instance.Type;

	public virtual List<INpcLookAtConfig>? LookAtConfigs
	{
		get
		{
			if (_LookAtConfigsInited)
			{
				return _LookAtConfigsCache;
			}
			_LookAtConfigsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int lookAtConfigsLength = Instance.LookAtConfigsLength;
			_LookAtConfigsCache = new List<INpcLookAtConfig>(lookAtConfigsLength);
			for (int i = 0; i < lookAtConfigsLength; i++)
			{
				_LookAtConfigsCache.Add(INpcLookAtConfig.Create(Instance.LookAtConfigs(i)));
			}
			return _LookAtConfigsCache;
		}
	}

	public static INpcStandbyShowMode Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcStandbyShowMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcStandbyShowMode
		{
			Instance = instance.Value
		};
	}
}
