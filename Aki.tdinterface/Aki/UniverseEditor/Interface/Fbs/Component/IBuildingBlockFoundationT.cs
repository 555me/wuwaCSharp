namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBuildingBlockFoundationT
{
	public EItemFoundation Type { get; set; }

	public IBuildingBlockFoundationT()
	{
		Type = EItemFoundation.CategoryMatching;
	}
}
