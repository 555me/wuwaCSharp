using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class NoiseRemovalComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<INoiseRemovalNode> Nodes;

	public string CompleteState;

	public INoiseRemovalBoarderBase? NoiseRemovalBoarder;

	public int? RotationAngle;
}
