namespace CSharpScript.Game.Module.AutoPilot;

public class EnableAutoPilot : AutoPilotDefine.IEnableAutoPilot
{
	public AutoPilotDefine.EEnableAutoPilot Value { get; set; }

	public AutoPilotDefine.EDisableAutoPilotReason? DisableReason { get; set; }
}
