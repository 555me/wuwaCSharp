namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDirectionFillT
{
	public EFillType Type { get; set; }

	public bool W { get; set; }

	public bool S { get; set; }

	public bool A { get; set; }

	public bool D { get; set; }

	public IDirectionFillT()
	{
		Type = EFillType.Fixed;
		W = false;
		S = false;
		A = false;
		D = false;
	}
}
