using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public class PhantomArenaSkillData : IPhantomArenaSkillData
{
	public bool IsOwn { get; set; }

	public int SkillId { get; set; }

	public bool IsPassive { get; set; }

	public string Icon { get; set; }

	public string SkillName { get; set; }

	public string SkillDesc { get; set; }

	public List<string> SkillDescParams { get; set; }

	public int CostConsume { get; set; }
}
