namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAnimSequenceBlendAnimTypeT
{
	public EBlendAnimType Type { get; set; }

	public string AnimSequence { get; set; }

	public float ProtectTime { get; set; }

	public byte NullMask { get; set; }

	public ISetAnimSequenceBlendAnimTypeT()
	{
		Type = EBlendAnimType.StateMachine;
		AnimSequence = null;
		ProtectTime = 0f;
		NullMask = 0;
	}
}
