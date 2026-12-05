using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class SkillTriggerInfo : ISkillTriggerInfo
{
	public EPhantomArenaBuffEffectType InteractType { get; set; }

	public List<int> SelectFightIdList { get; set; }

	public int SelectNum { get; set; }

	public int? SkillId { get; set; }

	public int? DataId { get; set; }

	public bool IsRole { get; set; }

	public bool IsPassive { get; set; }

	public bool IsFight { get; set; }

	public bool IsClickInteract { get; set; }
}
