namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerInMechT
{
	public EMechConditionType Type { get; set; }

	public bool IsInMech { get; set; }

	public ICheckPlayerInMechT()
	{
		Type = EMechConditionType.PlayerInMech;
		IsInMech = false;
	}
}
