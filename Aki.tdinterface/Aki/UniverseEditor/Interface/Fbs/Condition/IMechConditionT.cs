namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IMechConditionT
{
	public EMechConditionType Type { get; set; }

	public IMechConditionT()
	{
		Type = EMechConditionType.PlayerInMech;
	}
}
