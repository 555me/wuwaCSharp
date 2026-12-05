using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientPreEnableSubLevelsT
{
	public List<string> EnableLevels { get; set; }

	public List<string> DisableLevels { get; set; }

	public IEnableSubLevelTransitionWithSceneCaptureT TransitionOption { get; set; }

	public bool IsWaitForEnableComplete { get; set; }

	public byte NullMask { get; set; }

	public IClientPreEnableSubLevelsT()
	{
		EnableLevels = null;
		DisableLevels = null;
		TransitionOption = null;
		IsWaitForEnableComplete = false;
		NullMask = 0;
	}
}
