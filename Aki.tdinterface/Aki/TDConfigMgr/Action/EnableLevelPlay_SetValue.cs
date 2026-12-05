using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class EnableLevelPlay_SetValue
{
	public List<IEnableLevelPlayConfig> Configs;

	public EPlayerType? TargetPlayer;
}
