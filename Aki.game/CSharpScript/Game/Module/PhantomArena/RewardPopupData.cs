using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena;

public class RewardPopupData
{
	public required List<RewardTuple> RewardLists;

	public required UUIItem MountItem;

	public Nullable PosBias;
}
