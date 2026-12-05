using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayVoicePassengersConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayVoicePassengersConfig Instance;

	private List<int> _PassengersCache;

	private bool _PassengersInited;

	public virtual List<int> Passengers
	{
		get
		{
			if (_PassengersInited)
			{
				return _PassengersCache;
			}
			_PassengersInited = true;
			int passengersLength = Instance.PassengersLength;
			_PassengersCache = new List<int>(passengersLength);
			for (int i = 0; i < passengersLength; i++)
			{
				_PassengersCache.Add(Instance.Passengers(i));
			}
			return _PassengersCache;
		}
	}

	public virtual bool? MatchNone
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MatchNone;
		}
	}

	public static IPlayVoicePassengersConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayVoicePassengersConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayVoicePassengersConfig
		{
			Instance = instance.Value
		};
	}
}
