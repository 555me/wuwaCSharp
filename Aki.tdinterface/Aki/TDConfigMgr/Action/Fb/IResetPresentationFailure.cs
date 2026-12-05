using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResetPresentationFailure : IPresentationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResetPresentationFailure Instance;

	private List<int> _GamePlayCuesCache;

	private bool _GamePlayCuesInited;

	public override EResetPresentationType Type => (EResetPresentationType)Instance.Type;

	public virtual float Duration => Instance.Duration;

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

	public static IResetPresentationFailure Create(Aki.UniverseEditor.Interface.Fbs.Action.IResetPresentationFailure? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResetPresentationFailure
		{
			Instance = instance.Value
		};
	}
}
