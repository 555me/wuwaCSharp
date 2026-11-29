using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiStartT
{
	public EPerformerAiNodeType Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public List<TPerformerAiDecoratorUnion> Decorators { get; set; }

	public bool _FoldedForTree { get; set; }

	public TPerformerAiNodeUnion Child { get; set; }

	public byte NullMask { get; set; }

	public IPerformerAiStartT()
	{
		Type = EPerformerAiNodeType.Start;
		Id = 0;
		Desc = null;
		Decorators = null;
		_FoldedForTree = false;
		Child = null;
		NullMask = 0;
	}
}
