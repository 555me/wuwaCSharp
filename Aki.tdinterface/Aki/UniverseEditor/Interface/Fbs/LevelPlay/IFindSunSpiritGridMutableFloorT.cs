namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFindSunSpiritGridMutableFloorT
{
	public EFindSunSpiritGridType Type { get; set; }

	public EFindSunSpiritGridState State { get; set; }

	public bool SpreadDevice { get; set; }

	public byte NullMask { get; set; }

	public IFindSunSpiritGridMutableFloorT()
	{
		Type = EFindSunSpiritGridType.Empty;
		State = EFindSunSpiritGridState.Virtual;
		SpreadDevice = false;
		NullMask = 0;
	}
}
