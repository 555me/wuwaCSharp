using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeTalentTreeNodeRowData
{
	public int Row;

	public List<RoguelikeTalentTreeNodeData> NodeList = new List<RoguelikeTalentTreeNodeData>();

	public RoguelikeTalentTreeNodeRowData(int row, List<RoguelikeTalentTreeNodeData> nodeList)
	{
		Row = row;
		NodeList = nodeList;
	}
}
