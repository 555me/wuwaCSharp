using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeScheduleFixedPositions : ITimeScheduleRefreshPosition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleFixedPositions Instance;

	private List<PosA> _PositionsCache;

	private bool _PositionsInited;

	public override ETimeScheduleRefreshPositionType Type => (ETimeScheduleRefreshPositionType)Instance.Type;

	public virtual List<PosA> Positions
	{
		get
		{
			if (_PositionsInited)
			{
				return _PositionsCache;
			}
			_PositionsInited = true;
			int positionsLength = Instance.PositionsLength;
			_PositionsCache = new List<PosA>(positionsLength);
			for (int i = 0; i < positionsLength; i++)
			{
				_PositionsCache.Add(PosA.Create(Instance.Positions(i)));
			}
			return _PositionsCache;
		}
	}

	public static ITimeScheduleFixedPositions Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleFixedPositions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScheduleFixedPositions
		{
			Instance = instance.Value
		};
	}
}
