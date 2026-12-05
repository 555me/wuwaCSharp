namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFindSunSpiritGridEmptyT
{
	public EFindSunSpiritGridType Type { get; set; }

	public bool SpreadDevice { get; set; }

	public byte NullMask { get; set; }

	public IFindSunSpiritGridEmptyT()
	{
		Type = EFindSunSpiritGridType.Empty;
		SpreadDevice = false;
		NullMask = 0;
	}
}
