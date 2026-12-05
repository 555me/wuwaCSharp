using CSharpScript.Game.Module.PhantomArena.Battle.Model;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public class PhantomArenaBattleLoadingInfo : IPhantomArenaBattleLoadingInfo
{
	public int Index { get; set; }

	public bool IsMe { get; set; }

	public PhantomCardData CardData { get; set; }
}
