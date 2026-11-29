using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public interface IPhantomArenaSkillData
{
	bool IsOwn { get; set; }

	int SkillId { get; set; }

	bool IsPassive { get; set; }

	string Icon { get; set; }

	string SkillName { get; set; }

	string SkillDesc { get; set; }

	List<string> SkillDescParams { get; set; }

	int CostConsume { get; set; }
}
