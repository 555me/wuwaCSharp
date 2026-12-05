using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeFailPopView : UiViewBase
{
	private Action? ClosedCallback;

	public MatchThreeFailPopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		ClosedCallback = OpenParam as Action;
	}

	protected override void OnFinishShow()
	{
		CloseMe(OnCloseFinish);
	}

	private void OnCloseFinish(bool _)
	{
		ClosedCallback?.Invoke();
	}
}
