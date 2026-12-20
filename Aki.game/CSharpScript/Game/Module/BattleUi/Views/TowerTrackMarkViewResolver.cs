namespace CSharpScript.Game.Module.BattleUi.Views;

public class TowerTrackMarkViewResolver : ITrackMarkViewResolver
{
	public TrackedMark? TryCreate(ITrackData trackData)
	{
		if (!TowerDefenseController.Instance.CheckIsTowerEntity(trackData))
		{
			return null;
		}
		return new TrackedMarkForTower(trackData);
	}
}
