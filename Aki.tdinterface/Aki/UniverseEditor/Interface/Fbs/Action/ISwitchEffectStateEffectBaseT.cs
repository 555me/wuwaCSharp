namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchEffectStateEffectBaseT
{
	public ESwitchEffectStateEffectType Type { get; set; }

	public ISwitchEffectStateEffectBaseT()
	{
		Type = ESwitchEffectStateEffectType.ScreenEffect;
	}
}
