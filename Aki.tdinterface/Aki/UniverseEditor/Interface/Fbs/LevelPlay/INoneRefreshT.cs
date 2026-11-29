namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class INoneRefreshT
{
	public ELevelPlayRefreshType Type { get; set; }

	public INoneRefreshT()
	{
		Type = ELevelPlayRefreshType.None;
	}
}
