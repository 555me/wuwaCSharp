namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IProjectionMachineT
{
	public ESimpleGameplayType Type { get; set; }

	public int ItemId { get; set; }

	public string PhotoAsset { get; set; }

	public bool HideFixedPhoto { get; set; }

	public IProjectionMachinePhotoFilterT PhotoFilter { get; set; }

	public byte NullMask { get; set; }

	public IProjectionMachineT()
	{
		Type = ESimpleGameplayType.Cipher;
		ItemId = 0;
		PhotoAsset = null;
		HideFixedPhoto = false;
		PhotoFilter = null;
		NullMask = 0;
	}
}
