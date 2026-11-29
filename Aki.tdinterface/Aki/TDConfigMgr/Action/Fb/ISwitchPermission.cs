using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchPermission : SwitchSubLevels
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchPermission Instance;

	private List<string> _LevelsCache;

	private bool _LevelsInited;

	public override ESwitchSubLevelsType Type => (ESwitchSubLevelsType)Instance.Type;

	public virtual bool IsAllowClientSwitch => Instance.IsAllowClientSwitch;

	public virtual List<string> Levels
	{
		get
		{
			if (_LevelsInited)
			{
				return _LevelsCache;
			}
			_LevelsInited = true;
			int levelsLength = Instance.LevelsLength;
			_LevelsCache = new List<string>(levelsLength);
			for (int i = 0; i < levelsLength; i++)
			{
				_LevelsCache.Add(Instance.Levels(i));
			}
			return _LevelsCache;
		}
	}

	public static ISwitchPermission Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchPermission? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchPermission
		{
			Instance = instance.Value
		};
	}
}
