using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterComponentT
{
	public bool Disabled { get; set; }

	public TSpawnMonsterStartConditionUnion ActiveType { get; set; }

	public List<ISpawnMonsterConfigT> SpawnMonsterConfigs { get; set; }

	public bool IssharedHatred { get; set; }

	public ISpawnMonsterConstraintAnnularSectorT SpawnMonsterConstraintType { get; set; }

	public byte NullMask { get; set; }

	public ISpawnMonsterComponentT()
	{
		Disabled = false;
		ActiveType = null;
		SpawnMonsterConfigs = null;
		IssharedHatred = false;
		SpawnMonsterConstraintType = null;
		NullMask = 0;
	}
}
