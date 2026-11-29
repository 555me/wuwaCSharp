namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmotePlayT
{
	public EActorFxEmoteType Type { get; set; }

	public long FxEmoteId { get; set; }

	public IActorFxEmoteOverrideConfigT OverrideConfig { get; set; }

	public float DelayTime { get; set; }

	public bool LoopPlay { get; set; }

	public bool KeepPlay { get; set; }

	public byte NullMask { get; set; }

	public IActorFxEmotePlayT()
	{
		Type = EActorFxEmoteType.Play;
		FxEmoteId = 0L;
		OverrideConfig = null;
		DelayTime = 0f;
		LoopPlay = false;
		KeepPlay = false;
		NullMask = 0;
	}
}
