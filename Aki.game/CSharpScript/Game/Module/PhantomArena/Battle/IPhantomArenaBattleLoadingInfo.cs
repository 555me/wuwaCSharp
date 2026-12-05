using CSharpScript.Game.Module.PhantomArena.Battle.Model;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public interface IPhantomArenaBattleLoadingInfo
{
	int Index { get; set; }

	bool IsMe { get; set; }

	PhantomCardData CardData { get; set; }
}
