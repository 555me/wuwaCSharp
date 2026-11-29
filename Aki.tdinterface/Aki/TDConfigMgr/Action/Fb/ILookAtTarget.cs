using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILookAtTarget : IDefaultLookAtType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILookAtTarget Instance;

	private List<INpcLookAtConfig> _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	public override EDefaultLookAtType Type => (EDefaultLookAtType)Instance.Type;

	public virtual List<INpcLookAtConfig> LookAtConfigs
	{
		get
		{
			if (_LookAtConfigsInited)
			{
				return _LookAtConfigsCache;
			}
			_LookAtConfigsInited = true;
			int lookAtConfigsLength = Instance.LookAtConfigsLength;
			_LookAtConfigsCache = new List<INpcLookAtConfig>(lookAtConfigsLength);
			for (int i = 0; i < lookAtConfigsLength; i++)
			{
				_LookAtConfigsCache.Add(INpcLookAtConfig.Create(Instance.LookAtConfigs(i)));
			}
			return _LookAtConfigsCache;
		}
	}

	public static ILookAtTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.ILookAtTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILookAtTarget
		{
			Instance = instance.Value
		};
	}
}
