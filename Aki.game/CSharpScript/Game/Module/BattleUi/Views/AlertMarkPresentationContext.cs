using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlertMarkPresentationContext : IAlertMarkPresentationContext
{
	public required UUIItem ParentItem { get; init; }

	public required Action<int> EnsureAlertMarkAppliedCallback { get; init; }

	public void EnsureAlertMarkApplied(int entityId)
	{
		EnsureAlertMarkAppliedCallback(entityId);
	}
}
