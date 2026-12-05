namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractCameraOffsetConfigT
{
	public int CenterOffsetPercent { get; set; }

	public float OffsetZ { get; set; }

	public byte NullMask { get; set; }

	public IInteractCameraOffsetConfigT()
	{
		CenterOffsetPercent = 0;
		OffsetZ = 0f;
		NullMask = 0;
	}
}
