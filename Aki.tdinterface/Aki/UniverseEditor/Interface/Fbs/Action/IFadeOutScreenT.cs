namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeOutScreenT
{
	public IEaseDataT Ease { get; set; }

	public bool OnlyLowMemoryDeviceExecute { get; set; }

	public byte NullMask { get; set; }

	public IFadeOutScreenT()
	{
		Ease = null;
		OnlyLowMemoryDeviceExecute = false;
		NullMask = 0;
	}
}
