namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICommonRotationConfigT
{
	public ERotationType Type { get; set; }

	public float Time { get; set; }

	public float Cd { get; set; }

	public string Curve { get; set; }

	public byte NullMask { get; set; }

	public ICommonRotationConfigT()
	{
		Type = ERotationType.Relative;
		Time = 0f;
		Cd = 0f;
		Curve = null;
		NullMask = 0;
	}
}
