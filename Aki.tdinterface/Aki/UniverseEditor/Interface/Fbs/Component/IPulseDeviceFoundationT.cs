namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPulseDeviceFoundationT
{
	public EItemFoundation Type { get; set; }

	public IPulseDeviceFoundationT()
	{
		Type = EItemFoundation.CategoryMatching;
	}
}
