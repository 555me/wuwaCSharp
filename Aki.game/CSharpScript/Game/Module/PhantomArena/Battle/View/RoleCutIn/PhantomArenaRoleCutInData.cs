using System;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.RoleCutIn;

public class PhantomArenaRoleCutInData : IPhantomArenaRoleCutInData
{
	public int SkillId { get; set; }

	public Action CloseCallback { get; set; }
}
