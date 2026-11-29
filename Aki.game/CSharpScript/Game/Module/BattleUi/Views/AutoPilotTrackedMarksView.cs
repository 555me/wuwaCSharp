namespace CSharpScript.Game.Module.BattleUi.Views;

public class AutoPilotTrackedMarksView : BattleChildView
{
	private AutoPilotTrackMark? AutoPilotTrackMark;

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		AutoPilotTrackMark = new AutoPilotTrackMark();
		AutoPilotTrackMark.Initialize(RootItem);
	}

	public override void Reset()
	{
		base.Reset();
		AutoPilotTrackMark?.Destroy();
		AutoPilotTrackMark = null;
	}

	public void OnShowBattleChildViewPanel()
	{
		AutoPilotTrackMark?.OnUiShow();
	}

	public void Update(float delta)
	{
		AutoPilotTrackMark?.Update(delta);
	}

	public void OnHideBattleChildViewPanel()
	{
		AutoPilotTrackMark?.OnUiHide();
	}

	protected override bool DestroyOverride()
	{
		return true;
	}
}
