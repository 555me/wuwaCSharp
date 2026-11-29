namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayInteractResetOptionT
{
	public int Count { get; set; }

	public ELevelPlayInteractResetTime Type { get; set; }

	public ILevelPlayInteractResetOptionT()
	{
		Count = 0;
		Type = ELevelPlayInteractResetTime.Weekly;
	}
}
