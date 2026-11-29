using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMechaTrackScoreMechanismState : IMechaTrackScoreDetectionType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreMechanismState Instance;

	private List<IMechaTrackScoreMechanismStateType> _MechanismStateTypesCache;

	private bool _MechanismStateTypesInited;

	public override EMechaTrackScoreDetectionType Type => (EMechaTrackScoreDetectionType)Instance.Type;

	public virtual List<IMechaTrackScoreMechanismStateType> MechanismStateTypes
	{
		get
		{
			if (_MechanismStateTypesInited)
			{
				return _MechanismStateTypesCache;
			}
			_MechanismStateTypesInited = true;
			int mechanismStateTypesLength = Instance.MechanismStateTypesLength;
			_MechanismStateTypesCache = new List<IMechaTrackScoreMechanismStateType>(mechanismStateTypesLength);
			for (int i = 0; i < mechanismStateTypesLength; i++)
			{
				_MechanismStateTypesCache.Add(IMechaTrackScoreMechanismStateType.Create(Instance.MechanismStateTypes(i)));
			}
			return _MechanismStateTypesCache;
		}
	}

	public static IMechaTrackScoreMechanismState Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreMechanismState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaTrackScoreMechanismState
		{
			Instance = instance.Value
		};
	}
}
