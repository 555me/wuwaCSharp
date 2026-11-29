using System;

namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleTrapDefenseRoulette : ViewHotKeyHandleRoulette
{
	public ViewHotKeyHandleTrapDefenseRoulette(IOpenAndCloseViewHotKey parameters)
		: base(parameters)
	{
	}

	protected override void OnOpenViewImplement()
	{
		TrapDefenseRouletteMainViewProxy trapDefenseRouletteMainViewProxy = new TrapDefenseRouletteMainViewProxy();
		trapDefenseRouletteMainViewProxy.ActionType = (ERouletteActionType)Convert.ToInt32(ViewParam[0]);
		RouletteController.Instance.OpenRouletteMainView(trapDefenseRouletteMainViewProxy);
	}
}
