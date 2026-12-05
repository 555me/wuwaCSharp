using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreloadSubLevels : SwitchSubLevels
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreloadSubLevels Instance;

	private List<string> _PreloadLevelsCache;

	private bool _PreloadLevelsInited;

	public override ESwitchSubLevelsType Type => (ESwitchSubLevelsType)Instance.Type;

	public virtual List<string> PreloadLevels
	{
		get
		{
			if (_PreloadLevelsInited)
			{
				return _PreloadLevelsCache;
			}
			_PreloadLevelsInited = true;
			int preloadLevelsLength = Instance.PreloadLevelsLength;
			_PreloadLevelsCache = new List<string>(preloadLevelsLength);
			for (int i = 0; i < preloadLevelsLength; i++)
			{
				_PreloadLevelsCache.Add(Instance.PreloadLevels(i));
			}
			return _PreloadLevelsCache;
		}
	}

	public static IPreloadSubLevels Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreloadSubLevels? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreloadSubLevels
		{
			Instance = instance.Value
		};
	}
}
