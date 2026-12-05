using System;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.RoleCutIn;

public interface IPhantomArenaRoleCutInData
{
	int SkillId { get; set; }

	Action CloseCallback { get; set; }
}
