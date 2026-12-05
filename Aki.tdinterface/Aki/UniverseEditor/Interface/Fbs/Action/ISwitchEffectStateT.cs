namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchEffectStateT
{
	public EEffectType Type { get; set; }

	public string Path { get; set; }

	public TSwitchEffectStateEffectTypeUnion EffectType { get; set; }

	public int TargetStateIndex { get; set; }

	public ISwitchEffectStateT()
	{
		Type = EEffectType.Effect;
		Path = null;
		EffectType = null;
		TargetStateIndex = 0;
	}
}
