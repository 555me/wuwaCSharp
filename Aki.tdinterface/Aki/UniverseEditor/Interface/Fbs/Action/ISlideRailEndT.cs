namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlideRailEndT
{
	public TSlideRailEndUnion EndTarget { get; set; }

	public ISlideRailEndT()
	{
		EndTarget = null;
	}
}
