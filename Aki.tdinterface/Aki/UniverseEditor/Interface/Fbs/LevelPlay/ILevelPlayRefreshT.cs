namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayRefreshT
{
	public ELevelPlayRefreshType Type { get; set; }

	public ILevelPlayRefreshT()
	{
		Type = ELevelPlayRefreshType.None;
	}
}
