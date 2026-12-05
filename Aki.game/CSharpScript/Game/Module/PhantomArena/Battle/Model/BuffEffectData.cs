using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class BuffEffectData : IBuffEffectData
{
	public int SourceFightId { get; set; }

	public int SkillId { get; set; }

	public List<int> SelectFightIdList { get; set; }

	public PhantomBattleEffectResultInfo Effect { get; set; }

	public Nullable NotifyId { get; set; }
}
