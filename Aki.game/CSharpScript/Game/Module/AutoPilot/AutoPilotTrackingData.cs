namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotTrackingData : AutoPilotDefine.IAutoPilotTrackingData
{
	public required Vector TargetPos { get; set; }

	public int MapId { get; set; }
}
