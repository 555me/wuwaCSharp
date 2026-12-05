namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFindSunSpiritGridNormalFloorT
{
	public EFindSunSpiritGridType Type { get; set; }

	public bool SpreadDevice { get; set; }

	public byte NullMask { get; set; }

	public IFindSunSpiritGridNormalFloorT()
	{
		Type = EFindSunSpiritGridType.Empty;
		SpreadDevice = false;
		NullMask = 0;
	}
}
