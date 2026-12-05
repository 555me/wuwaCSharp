using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class LevelPrefabPerformComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<ITowardEntityConfig>? TowardEntity;

	public ILevelPrefabParamsConfig? PrefabParams;

	public List<IPrefabCompTransform>? CompTransform;
}
