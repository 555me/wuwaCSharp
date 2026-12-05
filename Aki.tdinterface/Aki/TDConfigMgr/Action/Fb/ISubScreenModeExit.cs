using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreenModeExit : ISubScreenModeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenModeExit Instance;

	private List<ISetSubScreenData> _ExitConfigsCache;

	private bool _ExitConfigsInited;

	public override ESubScreenOperationType Type => (ESubScreenOperationType)Instance.Type;

	public virtual List<ISetSubScreenData> ExitConfigs
	{
		get
		{
			if (_ExitConfigsInited)
			{
				return _ExitConfigsCache;
			}
			_ExitConfigsInited = true;
			int exitConfigsLength = Instance.ExitConfigsLength;
			_ExitConfigsCache = new List<ISetSubScreenData>(exitConfigsLength);
			for (int i = 0; i < exitConfigsLength; i++)
			{
				_ExitConfigsCache.Add(ISetSubScreenData.Create(Instance.ExitConfigs(i)));
			}
			return _ExitConfigsCache;
		}
	}

	public static ISubScreenModeExit Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenModeExit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreenModeExit
		{
			Instance = instance.Value
		};
	}
}
