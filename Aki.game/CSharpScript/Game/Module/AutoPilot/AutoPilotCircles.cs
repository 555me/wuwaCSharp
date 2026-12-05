using System.Collections.Generic;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotCircles : AutoPilotDefine.IAutoPilotCircles
{
	public List<int> RoadBuildIdArray { get; set; } = new List<int>();

	public List<int> CircleIds { get; set; } = new List<int>();
}
