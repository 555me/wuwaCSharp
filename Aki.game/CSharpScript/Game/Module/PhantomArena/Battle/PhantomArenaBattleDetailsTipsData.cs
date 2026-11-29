using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public class PhantomArenaBattleDetailsTipsData : IPhantomArenaBattleDetailsTipsData
{
	public UUIItem AttachItem { get; set; }

	public UUIItem TriggerItem { get; set; }

	public EPhantomArenaBattleDetailsPositionType PositionType { get; set; }

	public EPhantomArenaBattleDetailsTipsShowType ShowType { get; set; }
}
