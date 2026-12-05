namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkEffectPlayT
{
	public ETalkEffectActionType Type { get; set; }

	public ITalkCommonEffectT Effect { get; set; }

	public bool KeepPlay { get; set; }

	public string EffectKey { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public ITalkEffectPlayT()
	{
		Type = ETalkEffectActionType.Play;
		Effect = null;
		KeepPlay = false;
		EffectKey = null;
		DelayTime = 0f;
		NullMask = 0;
	}
}
