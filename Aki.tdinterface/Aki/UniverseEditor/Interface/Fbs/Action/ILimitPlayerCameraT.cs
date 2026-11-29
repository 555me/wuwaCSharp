namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerCameraT
{
	public ELimitPlayOperation Type { get; set; }

	public ILimitPlayerCameraT()
	{
		Type = ELimitPlayOperation.AllowCamera;
	}
}
