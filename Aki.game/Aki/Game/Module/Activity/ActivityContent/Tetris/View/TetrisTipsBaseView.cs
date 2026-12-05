using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisTipsBaseView : UiViewBase
{
	public TetrisTipsBaseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnFinishShow()
	{
		OnClose();
	}

	protected virtual void OnClose()
	{
		CloseMe();
	}
}
