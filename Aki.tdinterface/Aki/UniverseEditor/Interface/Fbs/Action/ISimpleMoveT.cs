using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISimpleMoveT
{
	public int Who { get; set; }

	public float UseTime { get; set; }

	public IVectorInfoT Pos { get; set; }

	public ISimpleMoveT()
	{
		Who = 0;
		UseTime = 0f;
		Pos = null;
	}
}
