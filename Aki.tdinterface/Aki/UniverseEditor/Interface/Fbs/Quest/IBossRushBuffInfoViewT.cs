namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IBossRushBuffInfoViewT
{
	public EInformationViewType Type { get; set; }

	public IBossRushBuffInfoViewT()
	{
		Type = EInformationViewType.LevelPlay;
	}
}
