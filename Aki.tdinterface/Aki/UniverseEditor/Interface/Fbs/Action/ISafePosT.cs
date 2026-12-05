namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISafePosT
{
	public ETeleportType Type { get; set; }

	public int FinalSafePosEntityId { get; set; }

	public byte NullMask { get; set; }

	public ISafePosT()
	{
		Type = ETeleportType.FixedPos;
		FinalSafePosEntityId = 0;
		NullMask = 0;
	}
}
