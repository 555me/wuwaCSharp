using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ExtraItemParams
{
	public required Func<StateExtraItemBase> Creator;

	public required EExtraItemType Type;

	public required string ResourceId;
}
