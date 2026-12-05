using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRangeLimitingConditionT
{
	public ERangeLimitingPriority Priority { get; set; }

	public IVectorInfoT Point { get; set; }

	public int Range { get; set; }

	public string RangeEffectPath { get; set; }

	public float OverRangeCountdown { get; set; }

	public int WarningRange { get; set; }

	public bool RequiresSecondConfirmation { get; set; }

	public List<int> RangeEntities { get; set; }

	public List<int> WarningRangeEntities { get; set; }

	public IWarningPreformT WarningPreform { get; set; }

	public List<int> AcceptableDungeonIds { get; set; }

	public bool OnlyFailOnceOutsideDungeon { get; set; }

	public byte NullMask { get; set; }

	public IRangeLimitingConditionT()
	{
		Priority = ERangeLimitingPriority.Low;
		Point = null;
		Range = 0;
		RangeEffectPath = null;
		OverRangeCountdown = 0f;
		WarningRange = 0;
		RequiresSecondConfirmation = false;
		RangeEntities = null;
		WarningRangeEntities = null;
		WarningPreform = null;
		AcceptableDungeonIds = null;
		OnlyFailOnceOutsideDungeon = false;
		NullMask = 0;
	}
}
