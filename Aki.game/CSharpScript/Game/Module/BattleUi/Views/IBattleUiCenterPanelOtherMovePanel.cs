using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public interface IBattleUiCenterPanelOtherMovePanel
{
	void Tick(float delta);

	void Destroy(Action? callback = null);
}
