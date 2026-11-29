using System;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisTipsWinView : TetrisTipsBaseView
{
	private Action? OnWinCallback;

	public TetrisTipsWinView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		base.OnStart();
		OnWinCallback = OpenParam as Action;
	}

	protected override void OnClose()
	{
		CloseMe((bool _) =>
		{
			OnWinCallback?.Invoke();
		});
	}
}
