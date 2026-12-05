namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMaxAlertValueT
{
	public EValueChangeType Type { get; set; }

	public IMaxAlertValueT()
	{
		Type = EValueChangeType.AddOrSub;
	}
}
