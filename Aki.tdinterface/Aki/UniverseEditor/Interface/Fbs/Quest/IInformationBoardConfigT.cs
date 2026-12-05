namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IInformationBoardConfigT
{
	public IDangoAbyssInformationBoardT InformationBoard { get; set; }

	public IInformationBoardConfigT()
	{
		InformationBoard = null;
	}
}
