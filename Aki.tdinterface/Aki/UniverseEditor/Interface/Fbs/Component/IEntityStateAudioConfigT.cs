namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityStateAudioConfigT
{
	public string State { get; set; }

	public string AkEvent { get; set; }

	public string LeaveAkEvent { get; set; }

	public IAudioFadeT AudioFade { get; set; }

	public bool IsBanVehicleRadio { get; set; }

	public byte NullMask { get; set; }

	public IEntityStateAudioConfigT()
	{
		State = null;
		AkEvent = null;
		LeaveAkEvent = null;
		AudioFade = null;
		IsBanVehicleRadio = false;
		NullMask = 0;
	}
}
