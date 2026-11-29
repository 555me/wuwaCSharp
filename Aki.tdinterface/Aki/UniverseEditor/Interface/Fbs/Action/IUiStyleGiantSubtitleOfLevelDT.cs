namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUiStyleGiantSubtitleOfLevelDT
{
	public EUiStyleTypeOfLevelD Type { get; set; }

	public EGiantSubtitleStyle Style { get; set; }

	public IUiStyleGiantSubtitleOfLevelDT()
	{
		Type = EUiStyleTypeOfLevelD.GiantSubtitle;
		Style = EGiantSubtitleStyle.Neutral;
	}
}
