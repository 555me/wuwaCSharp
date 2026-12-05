using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActiveRangeT
{
	public IVectorInfoT CheckPoint { get; set; }

	public int CheckEnterRange { get; set; }

	public int CheckLeaveRange { get; set; }

	public bool AllowRangeExceed { get; set; }

	public byte NullMask { get; set; }

	public IActiveRangeT()
	{
		CheckPoint = null;
		CheckEnterRange = 0;
		CheckLeaveRange = 0;
		AllowRangeExceed = false;
		NullMask = 0;
	}
}
