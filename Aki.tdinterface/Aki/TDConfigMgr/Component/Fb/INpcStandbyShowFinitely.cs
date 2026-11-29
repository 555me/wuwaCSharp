using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcStandbyShowFinitely : INpcStandbyShowMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcStandbyShowFinitely Instance;

	private List<INpcLookAtConfig>? _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	private List<INpcStandbyShowFinitelyInfo> _MontagesCache;

	private bool _MontagesInited;

	public override ENpcStandbyShowMode Type => (ENpcStandbyShowMode)Instance.Type;

	public override List<INpcLookAtConfig>? LookAtConfigs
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

	public virtual ENpcStandbyShowFinitelyPlayMode PlayMode => (ENpcStandbyShowFinitelyPlayMode)Instance.PlayMode;

	public virtual List<INpcStandbyShowFinitelyInfo> Montages
	{
		get
		{
			if (_MontagesInited)
			{
				return _MontagesCache;
			}
			_MontagesInited = true;
			int montagesLength = Instance.MontagesLength;
			_MontagesCache = new List<INpcStandbyShowFinitelyInfo>(montagesLength);
			for (int i = 0; i < montagesLength; i++)
			{
				_MontagesCache.Add(INpcStandbyShowFinitelyInfo.Create(Instance.Montages(i)));
			}
			return _MontagesCache;
		}
	}

	public static INpcStandbyShowFinitely Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcStandbyShowFinitely? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcStandbyShowFinitely
		{
			Instance = instance.Value
		};
	}
}
