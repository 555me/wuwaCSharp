using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTransitionView : UiViewBase
{
	public new TrapDefenseTransitionViewParams? OpenParam => base.OpenParam as TrapDefenseTransitionViewParams;

	public TrapDefenseTransitionView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnStart()
	{
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}

	protected override void OnBeforePlayCloseSequence()
	{
		OpenParam?.BeforeCloseCallback?.Invoke();
	}
}
