using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideSpecifyLevelPlayGroup : IHideGroupType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideSpecifyLevelPlayGroup Instance;

	private List<int> _LevelPlaysCache;

	private bool _LevelPlaysInited;

	public override EHideType Type => (EHideType)Instance.Type;

	public virtual List<int> LevelPlays
	{
		get
		{
			if (_LevelPlaysInited)
			{
				return _LevelPlaysCache;
			}
			_LevelPlaysInited = true;
			int levelPlaysLength = Instance.LevelPlaysLength;
			_LevelPlaysCache = new List<int>(levelPlaysLength);
			for (int i = 0; i < levelPlaysLength; i++)
			{
				_LevelPlaysCache.Add(Instance.LevelPlays(i));
			}
			return _LevelPlaysCache;
		}
	}

	public static IHideSpecifyLevelPlayGroup Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideSpecifyLevelPlayGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideSpecifyLevelPlayGroup
		{
			Instance = instance.Value
		};
	}
}
