using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtTaskT
{
	public ECommonBtNodeType Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public List<TCommonBtDecoratorUnion> Decorators { get; set; }

	public bool _FoldedForTree { get; set; }

	public ICommonBtActionInfoT ActionInfo { get; set; }

	public byte NullMask { get; set; }

	public ICommonBtTaskT()
	{
		Type = ECommonBtNodeType.Start;
		Id = 0;
		Desc = null;
		Decorators = null;
		_FoldedForTree = false;
		ActionInfo = null;
		NullMask = 0;
	}
}
