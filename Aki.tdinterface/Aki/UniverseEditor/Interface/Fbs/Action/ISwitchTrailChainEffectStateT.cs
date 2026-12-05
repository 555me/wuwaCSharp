namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchTrailChainEffectStateT
{
	public ESwitchEffectStateEffectType Type { get; set; }

	public int Count { get; set; }

	public TPos2Union Pos { get; set; }

	public ISwitchTrailChainEffectStateT()
	{
		Type = ESwitchEffectStateEffectType.ScreenEffect;
		Count = 0;
		Pos = null;
	}
}
