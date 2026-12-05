namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractEffectT
{
	public EInteractEffectType Type { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public IInteractEffectT()
	{
		Type = EInteractEffectType.ModifyTipText;
		DelayTime = 0f;
		NullMask = 0;
	}
}
