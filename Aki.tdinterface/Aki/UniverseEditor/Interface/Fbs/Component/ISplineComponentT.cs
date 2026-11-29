namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISplineComponentT
{
	public bool Disabled { get; set; }

	public TSplineOptionUnion Option { get; set; }

	public byte NullMask { get; set; }

	public ISplineComponentT()
	{
		Disabled = false;
		Option = null;
		NullMask = 0;
	}
}
