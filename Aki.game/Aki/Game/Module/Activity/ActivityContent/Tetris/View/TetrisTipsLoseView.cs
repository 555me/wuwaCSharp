using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisTipsLoseView : TetrisTipsBaseView
{
	public TetrisTipsLoseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnClose()
	{
		base.OnClose();
		(UiManager.Instance.GetViewByName(EUiViewName.TetrisPlayView) as TetrisPlayView)?.OpenLoseConfirm();
	}
}
