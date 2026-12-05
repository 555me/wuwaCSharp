using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IKeyRotatorConfigT
{
	public ERotationType Type { get; set; }

	public float Time { get; set; }

	public float Cd { get; set; }

	public string Curve { get; set; }

	public IVectorInfoT KeyRotator { get; set; }

	public byte NullMask { get; set; }

	public IKeyRotatorConfigT()
	{
		Type = ERotationType.Relative;
		Time = 0f;
		Cd = 0f;
		Curve = null;
		KeyRotator = null;
		NullMask = 0;
	}
}
