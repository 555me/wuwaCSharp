namespace Aki.TDConfigMgr.Action;

public class IProjectionMachine_SetValue
{
	public ESimpleGameplayType Type;

	public int ItemId;

	public string PhotoAsset;

	public bool? HideFixedPhoto;

	public IProjectionMachinePhotoFilter? PhotoFilter;
}
