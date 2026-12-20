using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechaRailParkourGameplay : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechaRailParkourGameplay Instance;

	private List<int> _RailEntityIdsCache;

	private bool _RailEntityIdsInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int RailEntityId => Instance.RailEntityId;

	public virtual string SlidePerformDaPath => Instance.SlidePerformDaPath;

	public virtual List<int> RailEntityIds
	{
		get
		{
			if (_RailEntityIdsInited)
			{
				return _RailEntityIdsCache;
			}
			_RailEntityIdsInited = true;
			int railEntityIdsLength = Instance.RailEntityIdsLength;
			_RailEntityIdsCache = new List<int>(railEntityIdsLength);
			for (int i = 0; i < railEntityIdsLength; i++)
			{
				_RailEntityIdsCache.Add(Instance.RailEntityIds(i));
			}
			return _RailEntityIdsCache;
		}
	}

	public static IMechaRailParkourGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechaRailParkourGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaRailParkourGameplay
		{
			Instance = instance.Value
		};
	}
}
