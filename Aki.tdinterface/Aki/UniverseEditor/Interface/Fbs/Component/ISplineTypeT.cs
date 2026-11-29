namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISplineTypeT
{
	public ESplineType Type { get; set; }

	public ISplineTypeT()
	{
		Type = ESplineType.Common;
	}
}
