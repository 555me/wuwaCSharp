using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtProbabilityT
{
	public ECommonBtNodeType Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public List<TCommonBtDecoratorUnion> Decorators { get; set; }

	public bool _FoldedForTree { get; set; }

	public List<TCommonBtNodeUnion> Children { get; set; }

	public List<float> RandomWeights { get; set; }

	public byte NullMask { get; set; }

	public ICommonBtProbabilityT()
	{
		Type = ECommonBtNodeType.Start;
		Id = 0;
		Desc = null;
		Decorators = null;
		_FoldedForTree = false;
		Children = null;
		RandomWeights = null;
		NullMask = 0;
	}
}
