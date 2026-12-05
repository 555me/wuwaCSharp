namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;

public class SolarSpeedInstanceDungeonViewModel : InstanceDungeonViewModelBase
{
	protected override bool OnCheckNeedOnTimer(int instanceId)
	{
		View.RefreshSolarSpeedInstance(0f, force: true);
		return true;
	}

	protected override void OnTimerRefreshFunction(float delta)
	{
		View.RefreshSolarSpeedInstance(delta);
	}
}
