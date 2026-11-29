using System.Collections.Generic;

namespace CSharpScript.Utils;

public class Node : INode
{
	public ENodeType NodeType { get; set; }

	public string Name { get; set; } = string.Empty;

	public TFormulaValue Value { get; set; }

	public List<INode>? Children { get; set; }
}
