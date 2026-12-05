using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleFunctionMenu : ViewHotKeyHandle
{
	public ViewHotKeyHandleFunctionMenu(IOpenAndCloseViewHotKey parameters)
		: base(parameters)
	{
	}

	protected override bool SpecialConditionCheck()
	{
		if (GameModeController.Instance.IsInInstance() || !BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.HomeButton))
		{
			EventSystem.Instance.Emit(EEventName.InputDistribute, ActionName);
			return false;
		}
		return true;
	}

	protected override bool CheckHasInputLimit()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		return LevelEventLockInputState.Instance.InputLimitView.Contains(ViewName.Value);
	}
}
