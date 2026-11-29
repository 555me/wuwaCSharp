using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IForceClosedRestrictionT
{
	public IVectorInfoT RangeCenter { get; set; }

	public int RangeRadius { get; set; }

	public List<int> RangeEntities { get; set; }

	public Aki.UniverseEditor.Interface.Fbs.Action.IPosAT FailedReturnPos { get; set; }

	public int FailedReturnPosEntityId { get; set; }

	public List<int> AllowDungeonList { get; set; }

	public bool OnlyFailOnceOutsideDungeon { get; set; }

	public byte NullMask { get; set; }

	public IForceClosedRestrictionT()
	{
		RangeCenter = null;
		RangeRadius = 0;
		RangeEntities = null;
		FailedReturnPos = null;
		FailedReturnPosEntityId = 0;
		AllowDungeonList = null;
		OnlyFailOnceOutsideDungeon = false;
		NullMask = 0;
	}
}
