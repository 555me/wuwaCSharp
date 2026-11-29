namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IItemFoundationTypeT
{
	public EItemFoundation Type { get; set; }

	public IItemFoundationTypeT()
	{
		Type = EItemFoundation.CategoryMatching;
	}
}
