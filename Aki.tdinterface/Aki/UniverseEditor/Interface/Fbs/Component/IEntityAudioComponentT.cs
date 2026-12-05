namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityAudioComponentT
{
	public bool Disabled { get; set; }

	public TAkEventTypeUnion AkEventType { get; set; }

	public EAudioRangeType AudioRangeType { get; set; }

	public byte NullMask { get; set; }

	public IEntityAudioComponentT()
	{
		Disabled = false;
		AkEventType = null;
		AudioRangeType = EAudioRangeType.SceneActorRefComp;
		NullMask = 0;
	}
}
