using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeNodeRowData
{
	public int Row;

	public List<RoverlikeTalentNodeData> NodeList = new List<RoverlikeTalentNodeData>();

	public RoverlikeTalentTreeNodeRowData(int row, List<RoverlikeTalentNodeData> nodeList)
	{
		Row = row;
		NodeList = nodeList;
	}
}
