using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPostAkEventT
{
	public TPostAkEventUnion EventConfig { get; set; }

	public bool PersistWhenExitDungeon { get; set; }

	public EMusicEventType MusicEventType { get; set; }

	public bool IsBanVehicleRadio { get; set; }

	public float FadeOutTimeWhenFlowEnd { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public IPostAkEventT()
	{
		EventConfig = null;
		PersistWhenExitDungeon = false;
		MusicEventType = EMusicEventType.HcMusicBattle;
		IsBanVehicleRadio = false;
		FadeOutTimeWhenFlowEnd = 0f;
		DelayTime = 0f;
		NullMask = 0;
	}
}
