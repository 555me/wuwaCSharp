namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPathLineFacingTypeT
{
	public EPathLineFacingType Type { get; set; }

	public IPathLineFacingTypeT()
	{
		Type = EPathLineFacingType.Current;
	}
}
