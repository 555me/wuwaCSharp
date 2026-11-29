namespace Aki.Game.Module.MechaSystem.View;

public class MechaTabSequence : UiTabViewBehavior
{
	private MechaTabViewBase? TabView;

	public void SetTabView(MechaTabViewBase tabView)
	{
		TabView = tabView;
	}

	public override void Init()
	{
	}

	public override void Begin()
	{
	}

	public override void ShowFromToggle()
	{
		TabView?.PlayShowSequence();
	}

	public override void ShowFromView()
	{
		TabView?.PlayShowSequence();
	}

	public override void Hide()
	{
		TabView?.StopShowSequence();
	}

	public override void Destroy()
	{
		TabView = null;
	}
}
