namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggerVoiceDialoguesT
{
	public EInteractEffectType Type { get; set; }

	public float DelayTime { get; set; }

	public IPlayFlowT Flow { get; set; }

	public bool ShowTalker { get; set; }

	public byte NullMask { get; set; }

	public ITriggerVoiceDialoguesT()
	{
		Type = EInteractEffectType.ModifyTipText;
		DelayTime = 0f;
		Flow = null;
		ShowTalker = false;
		NullMask = 0;
	}
}
