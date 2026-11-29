using System;
using CSharpScript.Game.Ui;

public class ActivityTurntableRewardView : UiViewBase
{
	private Action? CloseFunc;

	public ActivityTurntableRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe((bool _) =>
		{
			CloseFunc?.Invoke();
		});
	}

	protected override void OnStart()
	{
		CloseFunc = OpenParam as Action;
	}
}
