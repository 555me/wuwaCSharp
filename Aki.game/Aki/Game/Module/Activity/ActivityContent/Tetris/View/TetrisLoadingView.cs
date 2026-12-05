using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisLoadingView : UiViewBase
{
	private int? ChallengeId;

	public TetrisLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		UiManager.Instance.OpenView(EUiViewName.TetrisPlayView, ChallengeId, (bool value, int viewId) =>
		{
			CloseMe();
		});
	}

	protected override void OnStart()
	{
		ChallengeId = OpenParam as int?;
	}

	protected override void OnBeforeDestroy()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.TetrisPlayView) is TetrisPlayView tetrisPlayView)
		{
			tetrisPlayView.RefreshEndlessLoading();
		}
	}
}
