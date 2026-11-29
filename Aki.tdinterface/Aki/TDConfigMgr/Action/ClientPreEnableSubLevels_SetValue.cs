using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ClientPreEnableSubLevels_SetValue
{
	public List<string> EnableLevels;

	public List<string> DisableLevels;

	public IEnableSubLevelTransitionWithSceneCapture? TransitionOption;

	public bool? IsWaitForEnableComplete;
}
