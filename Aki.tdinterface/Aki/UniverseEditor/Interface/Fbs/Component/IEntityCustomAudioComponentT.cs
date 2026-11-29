namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityCustomAudioComponentT
{
	public bool Disabled { get; set; }

	public TAkEventTypeUnion AkEventType { get; set; }

	public EAudioRangeType AudioRangeType { get; set; }

	public TAudioControlTypeUnion AudioControlType { get; set; }

	public byte NullMask { get; set; }

	public IEntityCustomAudioComponentT()
	{
		Disabled = false;
		AkEventType = null;
		AudioRangeType = EAudioRangeType.SceneActorRefComp;
		AudioControlType = null;
		NullMask = 0;
	}
}
