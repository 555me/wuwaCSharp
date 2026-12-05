using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartThrowStrategyT
{
	public List<TDartboardZoneUnion> FinalRoundZones { get; set; }

	public List<TDartboardZoneUnion> CatchUpZones { get; set; }

	public List<TDartboardZoneUnion> NormalZones { get; set; }

	public IDartStrategyErrorT Error { get; set; }

	public IDartThrowStrategyT()
	{
		FinalRoundZones = null;
		CatchUpZones = null;
		NormalZones = null;
		Error = null;
	}
}
