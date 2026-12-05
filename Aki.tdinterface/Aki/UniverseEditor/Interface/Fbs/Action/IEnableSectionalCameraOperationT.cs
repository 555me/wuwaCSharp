namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableSectionalCameraOperationT
{
	public ECameraOperationType Type { get; set; }

	public bool EnableRotate { get; set; }

	public bool EnableZoom { get; set; }

	public byte NullMask { get; set; }

	public IEnableSectionalCameraOperationT()
	{
		Type = ECameraOperationType.Enable;
		EnableRotate = false;
		EnableZoom = false;
		NullMask = 0;
	}
}
