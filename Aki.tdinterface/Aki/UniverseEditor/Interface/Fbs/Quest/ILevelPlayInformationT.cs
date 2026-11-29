using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILevelPlayInformationT
{
	public string TidMainTitle { get; set; }

	public List<IInformationSubTitleT> SubTitles { get; set; }

	public ILevelPlayInformationT()
	{
		TidMainTitle = null;
		SubTitles = null;
	}
}
