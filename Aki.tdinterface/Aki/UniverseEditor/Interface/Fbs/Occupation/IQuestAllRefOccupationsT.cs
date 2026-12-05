using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IQuestAllRefOccupationsT
{
	public int QuestId { get; set; }

	public List<INodeRefOccupationDataT> QuestActiveOccupations { get; set; }

	public List<INodeRefOccupationDataT> QuestAcceptOccupations { get; set; }

	public List<INodeRefOccupationsT> NodeOccupations { get; set; }

	public IQuestAllRefOccupationsT()
	{
		QuestId = 0;
		QuestActiveOccupations = null;
		QuestAcceptOccupations = null;
		NodeOccupations = null;
	}
}
