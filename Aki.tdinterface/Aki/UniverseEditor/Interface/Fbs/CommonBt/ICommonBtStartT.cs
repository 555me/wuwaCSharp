using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtStartT
{
	public ECommonBtNodeType Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public List<TCommonBtDecoratorUnion> Decorators { get; set; }

	public bool _FoldedForTree { get; set; }

	public TCommonBtNodeUnion Child { get; set; }

	public byte NullMask { get; set; }

	public ICommonBtStartT()
	{
		Type = ECommonBtNodeType.Start;
		Id = 0;
		Desc = null;
		Decorators = null;
		_FoldedForTree = false;
		Child = null;
		NullMask = 0;
	}
}
