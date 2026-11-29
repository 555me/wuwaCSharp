using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public interface IAlertMarkPresentationContext
{
	UUIItem ParentItem { get; }

	void EnsureAlertMarkApplied(int entityId);
}
