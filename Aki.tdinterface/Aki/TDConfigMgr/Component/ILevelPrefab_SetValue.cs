using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ILevelPrefab_SetValue
{
	public EModelType Type;

	public ELevelPrefabBpType BlueprintPath;

	public string PrefabPath;

	public int? NameOffsetZ;

	public List<IPrefabStateConfig> PrefabStateList;

	public List<IPrefabEffectConfig> EffectStateList;
}
