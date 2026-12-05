using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public interface ISkillTriggerInfo
{
	EPhantomArenaBuffEffectType InteractType { get; set; }

	List<int> SelectFightIdList { get; set; }

	int SelectNum { get; set; }

	int? SkillId { get; set; }

	int? DataId { get; set; }

	bool IsRole { get; set; }

	bool IsPassive { get; set; }

	bool IsFight { get; set; }

	bool IsClickInteract { get; set; }
}
