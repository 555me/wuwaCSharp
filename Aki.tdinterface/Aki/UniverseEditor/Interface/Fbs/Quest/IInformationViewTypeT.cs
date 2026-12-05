namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IInformationViewTypeT
{
	public EInformationViewType Type { get; set; }

	public IInformationViewTypeT()
	{
		Type = EInformationViewType.LevelPlay;
	}
}
