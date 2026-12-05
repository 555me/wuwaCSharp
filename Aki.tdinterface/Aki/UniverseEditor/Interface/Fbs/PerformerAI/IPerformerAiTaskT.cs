using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiTaskT
{
	public EPerformerAiNodeType Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public List<TPerformerAiDecoratorUnion> Decorators { get; set; }

	public bool _FoldedForTree { get; set; }

	public IActionInfoT Action { get; set; }

	public byte NullMask { get; set; }

	public IPerformerAiTaskT()
	{
		Type = EPerformerAiNodeType.Start;
		Id = 0;
		Desc = null;
		Decorators = null;
		_FoldedForTree = false;
		Action = null;
		NullMask = 0;
	}
}
