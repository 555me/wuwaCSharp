using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateRepPerfEffects : IStateRepPerfBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfEffects Instance;

	private List<int> _GamePlayCuesCache;

	private bool _GamePlayCuesInited;

	public override EStateRepPerfType Type => (EStateRepPerfType)Instance.Type;

	public virtual List<int> GamePlayCues
	{
		get
		{
			if (_GamePlayCuesInited)
			{
				return _GamePlayCuesCache;
			}
			_GamePlayCuesInited = true;
			int gamePlayCuesLength = Instance.GamePlayCuesLength;
			_GamePlayCuesCache = new List<int>(gamePlayCuesLength);
			for (int i = 0; i < gamePlayCuesLength; i++)
			{
				_GamePlayCuesCache.Add(Instance.GamePlayCues(i));
			}
			return _GamePlayCuesCache;
		}
	}

	public static IStateRepPerfEffects Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfEffects? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateRepPerfEffects
		{
			Instance = instance.Value
		};
	}
}
