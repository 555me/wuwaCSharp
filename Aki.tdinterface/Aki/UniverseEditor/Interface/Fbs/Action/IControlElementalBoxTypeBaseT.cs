namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IControlElementalBoxTypeBaseT
{
	public EControlElementalBoxType Type { get; set; }

	public IControlElementalBoxTypeBaseT()
	{
		Type = EControlElementalBoxType.Capture;
	}
}
