using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoLevelCenter_SetValue
{
	public EWuWaGoEntityType Type;

	public string LevelKey;

	public List<int> LevelEntityIds;

	public string? EdActorPath;
}
