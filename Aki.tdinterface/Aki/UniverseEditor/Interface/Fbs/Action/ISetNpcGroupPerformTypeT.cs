namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNpcGroupPerformTypeT
{
	public ENpcGroupPerformType Type { get; set; }

	public ISetNpcGroupPerformTypeT()
	{
		Type = ENpcGroupPerformType.HandInHand;
	}
}
