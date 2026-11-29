using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITuningStandGridBoard
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITuningStandGridBoard Instance;

	private List<ETuningStandGridType> _GridsCache;

	private bool _GridsInited;

	public virtual List<ETuningStandGridType> Grids
	{
		get
		{
			if (_GridsInited)
			{
				return _GridsCache;
			}
			_GridsInited = true;
			int gridsLength = Instance.GridsLength;
			_GridsCache = new List<ETuningStandGridType>(gridsLength);
			for (int i = 0; i < gridsLength; i++)
			{
				_GridsCache.Add((ETuningStandGridType)Instance.Grids(i));
			}
			return _GridsCache;
		}
	}

	public static ITuningStandGridBoard Create(Aki.UniverseEditor.Interface.Fbs.Action.ITuningStandGridBoard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITuningStandGridBoard
		{
			Instance = instance.Value
		};
	}
}
