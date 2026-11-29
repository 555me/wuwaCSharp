using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class ActionPlotInterludeAction : ActionParams
{
	public float FadeInTime;

	public float FadeOutTime;

	public List<ActionInfo>? ActionList;
}
