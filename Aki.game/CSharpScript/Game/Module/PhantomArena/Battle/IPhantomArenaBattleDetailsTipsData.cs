using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public interface IPhantomArenaBattleDetailsTipsData
{
	UUIItem AttachItem { get; set; }

	UUIItem TriggerItem { get; set; }

	EPhantomArenaBattleDetailsPositionType PositionType { get; set; }

	EPhantomArenaBattleDetailsTipsShowType ShowType { get; set; }
}
