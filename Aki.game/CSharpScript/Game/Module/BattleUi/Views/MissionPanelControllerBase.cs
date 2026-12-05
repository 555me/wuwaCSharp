namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class MissionPanelControllerBase
{
	protected abstract EMissionPanelControllerType ControllerType { get; }

	public abstract void AddEvents();

	public abstract void RemoveEvents();

	public abstract void OnDestroy();
}
