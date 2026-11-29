namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchScreenEffectStateT
{
	public ESwitchEffectStateEffectType Type { get; set; }

	public string Path { get; set; }

	public ISwitchScreenEffectStateT()
	{
		Type = ESwitchEffectStateEffectType.ScreenEffect;
		Path = null;
	}
}
