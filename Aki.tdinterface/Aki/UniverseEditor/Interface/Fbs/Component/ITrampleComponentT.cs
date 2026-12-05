using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITrampleComponentT
{
	public bool Disabled { get; set; }

	public IConditionGroupT Condition { get; set; }

	public ITrampleRayDetectionT RayDetectionCondition { get; set; }

	public IEntityMatchT Match { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public float DownTime { get; set; }

	public float StayTime { get; set; }

	public float UpTime { get; set; }

	public bool IsResetGear { get; set; }

	public IEnterLeaveRadiusT ShowLandTipRadius { get; set; }

	public bool StopTeleControlMove { get; set; }

	public TTrampleTipOptionUnion TrampleTipOption { get; set; }

	public List<IActionInfoT> EnterActions { get; set; }

	public List<IActionInfoT> ExitActions { get; set; }

	public byte NullMask { get; set; }

	public ITrampleComponentT()
	{
		Disabled = false;
		Condition = null;
		RayDetectionCondition = null;
		Match = null;
		MatchRoleOption = null;
		DownTime = 0f;
		StayTime = 0f;
		UpTime = 0f;
		IsResetGear = false;
		ShowLandTipRadius = null;
		StopTeleControlMove = false;
		TrampleTipOption = null;
		EnterActions = null;
		ExitActions = null;
		NullMask = 0;
	}
}
