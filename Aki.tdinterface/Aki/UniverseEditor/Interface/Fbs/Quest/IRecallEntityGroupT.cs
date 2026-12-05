using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallEntityGroupT
{
	public int Index { get; set; }

	public string Source { get; set; }

	public int LevelId { get; set; }

	public List<int> Entities { get; set; }

	public IRecallEntityGroupT()
	{
		Index = 0;
		Source = null;
		LevelId = 0;
		Entities = null;
	}
}
