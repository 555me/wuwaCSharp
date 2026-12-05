using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public interface IBuffEffectData
{
	int SourceFightId { get; set; }

	int SkillId { get; set; }

	List<int> SelectFightIdList { get; set; }

	PhantomBattleEffectResultInfo Effect { get; set; }

	Nullable NotifyId { get; set; }
}
