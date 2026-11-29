using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGrabComponentT
{
	public bool Disabled { get; set; }

	public IVectorInfoT GrabPos { get; set; }

	public int ThrowPow { get; set; }

	public int ThrowHight { get; set; }

	public byte NullMask { get; set; }

	public IGrabComponentT()
	{
		Disabled = false;
		GrabPos = null;
		ThrowPow = 0;
		ThrowHight = 0;
		NullMask = 0;
	}
}
