using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ManualOccupations : ActionParams
{
	private IManualOccupations Instance;

	private List<string> _OccupationsCache;

	private bool _OccupationsInited;

	public virtual EOccupationActionType OccupationType => (EOccupationActionType)Instance.OccupationType;

	public virtual List<string> Occupations
	{
		get
		{
			if (_OccupationsInited)
			{
				return _OccupationsCache;
			}
			_OccupationsInited = true;
			int occupationsLength = Instance.OccupationsLength;
			_OccupationsCache = new List<string>(occupationsLength);
			for (int i = 0; i < occupationsLength; i++)
			{
				_OccupationsCache.Add(Instance.Occupations(i));
			}
			return _OccupationsCache;
		}
	}

	public static ManualOccupations Create(IManualOccupations? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ManualOccupations
		{
			Instance = instance.Value
		};
	}
}
