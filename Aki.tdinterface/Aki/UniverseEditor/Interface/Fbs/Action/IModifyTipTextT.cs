namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyTipTextT
{
	public EInteractEffectType Type { get; set; }

	public float DelayTime { get; set; }

	public string TipText { get; set; }

	public byte NullMask { get; set; }

	public IModifyTipTextT()
	{
		Type = EInteractEffectType.ModifyTipText;
		DelayTime = 0f;
		TipText = null;
		NullMask = 0;
	}
}
