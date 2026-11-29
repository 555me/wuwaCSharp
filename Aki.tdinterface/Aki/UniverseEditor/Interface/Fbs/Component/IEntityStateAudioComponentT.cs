using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityStateAudioComponentT
{
	public bool Disabled { get; set; }

	public TAkEventTypeUnion AkEventType { get; set; }

	public EAudioRangeType AudioRangeType { get; set; }

	public List<IEntityStateAudioConfigT> Config { get; set; }

	public byte NullMask { get; set; }

	public IEntityStateAudioComponentT()
	{
		Disabled = false;
		AkEventType = null;
		AudioRangeType = EAudioRangeType.SceneActorRefComp;
		Config = null;
		NullMask = 0;
	}
}
