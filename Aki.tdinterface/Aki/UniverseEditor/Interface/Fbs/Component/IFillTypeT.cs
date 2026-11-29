namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFillTypeT
{
	public EFillType Type { get; set; }

	public IFillTypeT()
	{
		Type = EFillType.Fixed;
	}
}
