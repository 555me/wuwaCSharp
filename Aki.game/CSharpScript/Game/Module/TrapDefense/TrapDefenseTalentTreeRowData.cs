using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeRowData
{
	public int Row;

	public List<TrapDefenseTalentTreeNodeData> NodeList = new List<TrapDefenseTalentTreeNodeData>();

	public static TrapDefenseTalentTreeRowData Create(int row, List<TrapDefenseTalentTreeNodeData> nodeList)
	{
		return new TrapDefenseTalentTreeRowData
		{
			Row = row,
			NodeList = nodeList
		};
	}
}
