using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class UndergroundComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int TestState;

	public bool IsRestartPlayer;

	public List<string> DestroyTag;

	public List<IUndergroundStateInfo> StateInfo;
}
