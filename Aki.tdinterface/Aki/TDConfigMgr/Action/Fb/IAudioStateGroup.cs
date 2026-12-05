using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAudioStateGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAudioStateGroup Instance;

	private List<string> _StatesCache;

	private bool _StatesInited;

	public virtual string Group => Instance.Group;

	public virtual List<string> States
	{
		get
		{
			if (_StatesInited)
			{
				return _StatesCache;
			}
			_StatesInited = true;
			int statesLength = Instance.StatesLength;
			_StatesCache = new List<string>(statesLength);
			for (int i = 0; i < statesLength; i++)
			{
				_StatesCache.Add(Instance.States(i));
			}
			return _StatesCache;
		}
	}

	public static IAudioStateGroup Create(Aki.UniverseEditor.Interface.Fbs.Action.IAudioStateGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAudioStateGroup
		{
			Instance = instance.Value
		};
	}
}
