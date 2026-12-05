namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFixedDateTimeRefreshT
{
	public ELevelPlayRefreshType Type { get; set; }

	public ELevelPlayInteractResetTime UpdateType { get; set; }

	public IFixedDateTimeRefreshT()
	{
		Type = ELevelPlayRefreshType.None;
		UpdateType = ELevelPlayInteractResetTime.Weekly;
	}
}
