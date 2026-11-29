namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBoxAkEventT
{
	public EAkEventType Type { get; set; }

	public EAudioType AudioType { get; set; }

	public int Priority { get; set; }

	public IBoxAkEventT()
	{
		Type = EAkEventType.Point;
		AudioType = EAudioType.AudioAMB;
		Priority = 0;
	}
}
