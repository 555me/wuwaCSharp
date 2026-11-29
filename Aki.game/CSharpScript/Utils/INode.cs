using System.Collections.Generic;

namespace CSharpScript.Utils;

public interface INode
{
	ENodeType NodeType { get; set; }

	string Name { get; set; }

	TFormulaValue Value { get; set; }

	List<INode>? Children { get; set; }
}
