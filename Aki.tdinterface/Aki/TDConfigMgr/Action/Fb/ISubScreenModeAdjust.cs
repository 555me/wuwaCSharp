using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreenModeAdjust : ISubScreenModeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenModeAdjust Instance;

	private List<ISetSubScreenData> _AdjustConfigsCache;

	private bool _AdjustConfigsInited;

	public override ESubScreenOperationType Type => (ESubScreenOperationType)Instance.Type;

	public virtual List<ISetSubScreenData> AdjustConfigs
	{
		get
		{
			if (_AdjustConfigsInited)
			{
				return _AdjustConfigsCache;
			}
			_AdjustConfigsInited = true;
			int adjustConfigsLength = Instance.AdjustConfigsLength;
			_AdjustConfigsCache = new List<ISetSubScreenData>(adjustConfigsLength);
			for (int i = 0; i < adjustConfigsLength; i++)
			{
				_AdjustConfigsCache.Add(ISetSubScreenData.Create(Instance.AdjustConfigs(i)));
			}
			return _AdjustConfigsCache;
		}
	}

	public static ISubScreenModeAdjust Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenModeAdjust? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreenModeAdjust
		{
			Instance = instance.Value
		};
	}
}
