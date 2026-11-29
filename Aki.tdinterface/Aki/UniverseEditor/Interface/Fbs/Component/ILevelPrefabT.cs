using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelPrefabT
{
	public EModelType Type { get; set; }

	public ELevelPrefabBpType BlueprintPath { get; set; }

	public string PrefabPath { get; set; }

	public int NameOffsetZ { get; set; }

	public List<IPrefabStateConfigT> PrefabStateList { get; set; }

	public List<IPrefabEffectConfigT> EffectStateList { get; set; }

	public byte NullMask { get; set; }

	public ILevelPrefabT()
	{
		Type = EModelType.LevelPrefab;
		BlueprintPath = ELevelPrefabBpType.Item;
		PrefabPath = null;
		NameOffsetZ = 0;
		PrefabStateList = null;
		EffectStateList = null;
		NullMask = 0;
	}
}
